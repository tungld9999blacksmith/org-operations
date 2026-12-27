using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace HRM.Onboarding.Common.Files;

/// <param name="Number">Row number as Excel shows it (the header is row 1).</param>
internal sealed record PeopleRow(int Number, string? FullName, string? Email, string? JobTitle, string? Department, string? IdNumber);

/// <summary>Reads a list of new hires from CSV or XLSX. Only the first sheet, plain values, no formulas.</summary>
internal static class PeopleSheet
{
    public const int MaxRows = 500;
    private const int MaxColumns = 50;
    private const int MaxPartBytes = 20 * 1024 * 1024;

    private static readonly Dictionary<string, string[]> Headers = new()
    {
        ["fullName"] = ["FULL NAME", "NAME", "HO TEN", "HO VA TEN"],
        ["email"] = ["EMAIL", "E-MAIL"],
        ["jobTitle"] = ["JOB TITLE", "TITLE", "POSITION", "CHUC DANH", "VI TRI"],
        ["department"] = ["DEPARTMENT", "PHONG BAN"],
        ["idNumber"] = ["ID NUMBER", "IDENTITY NUMBER", "CCCD", "SO CCCD"],
    };

    /// <exception cref="FormatException">The file cannot be used; the message says what to fix.</exception>
    public static IReadOnlyList<PeopleRow> Read(UploadedFile file)
    {
        List<(int Number, string[] Cells)> rows;
        try
        {
            rows = file.ContentType == UploadedFile.Csv ? ReadCsv(file.Content) : ReadXlsx(file.Content);
        }
        catch (Exception ex) when (ex is InvalidDataException or XmlException)
        {
            throw new FormatException("The file cannot be read. Save it again as .xlsx or .csv.", ex);
        }

        rows.RemoveAll(r => r.Cells.All(string.IsNullOrWhiteSpace));
        if (rows.Count == 0)
        {
            throw new FormatException("The file is empty.");
        }

        var header = rows[0].Cells.Select(DocumentChecker.Fold).ToList();
        var columns = Headers.ToDictionary(h => h.Key, h => header.FindIndex(h.Value.Contains));
        if (columns["fullName"] < 0)
        {
            throw new FormatException("The first row needs a \"Full name\" column.");
        }

        if (rows.Count - 1 > MaxRows)
        {
            throw new FormatException($"Import at most {MaxRows} new hires at a time.");
        }

        return rows.Skip(1).Select(r => new PeopleRow(r.Number, Cell(r.Cells, "fullName"), Cell(r.Cells, "email"), Cell(r.Cells, "jobTitle"),
            Cell(r.Cells, "department"), Cell(r.Cells, "idNumber"))).ToList();

        string? Cell(string[] cells, string column) =>
            columns[column] is >= 0 and var i && i < cells.Length && !string.IsNullOrWhiteSpace(cells[i]) ? cells[i].Trim() : null;
    }

    private static List<(int, string[])> ReadCsv(byte[] content)
    {
        var text = Encoding.UTF8.GetString(content).TrimStart('\uFEFF');
        var firstLine = text.Split('\n', 2)[0];
        var separator = new[] { ',', ';', '\t' }.MaxBy(c => firstLine.Count(x => x == c));

        var rows = new List<(int, string[])>();
        var cells = new List<string>();
        var cell = new StringBuilder();
        var quoted = false;
        for (var i = 0; i <= text.Length; i++)
        {
            var c = i < text.Length ? text[i] : '\n';
            if (quoted && i < text.Length)
            {
                if (c != '"')
                {
                    cell.Append(c);
                }
                else if (i + 1 < text.Length && text[i + 1] == '"')
                {
                    cell.Append('"');
                    i++;
                }
                else
                {
                    quoted = false;
                }
            }
            else if (c == '"' && cell.Length == 0)
            {
                quoted = true;
            }
            else if (c == separator || c == '\n')
            {
                cells.Add(cell.ToString());
                cell.Clear();
                if (c == '\n')
                {
                    rows.Add((rows.Count + 1, cells.ToArray()));
                    cells.Clear();
                }
            }
            else if (c != '\r')
            {
                cell.Append(c);
            }
        }

        return rows;
    }

    private static List<(int, string[])> ReadXlsx(byte[] content)
    {
        using var archive = new ZipArchive(new MemoryStream(content), ZipArchiveMode.Read);
        var sheet = archive.Entries.Where(e => e.FullName.StartsWith("xl/worksheets/sheet", StringComparison.OrdinalIgnoreCase))
                        .OrderBy(e => e.FullName.Length).ThenBy(e => e.FullName, StringComparer.Ordinal).FirstOrDefault()
                    ?? throw new InvalidDataException("No worksheet.");
        var strings = archive.GetEntry("xl/sharedStrings.xml") is { } shared
            ? Load(shared).Root!.Elements().Where(e => e.Name.LocalName == "si").Select(TextOf).ToList()
            : [];

        var rows = new List<(int, string[])>();
        foreach (var row in Load(sheet).Descendants().Where(e => e.Name.LocalName == "row"))
        {
            var cells = new List<string>();
            foreach (var cell in row.Elements().Where(e => e.Name.LocalName == "c"))
            {
                var column = ColumnOf((string?)cell.Attribute("r")) ?? cells.Count;
                if (column >= MaxColumns)
                {
                    break;
                }

                while (cells.Count < column)
                {
                    cells.Add(string.Empty);
                }

                var value = cell.Elements().FirstOrDefault(e => e.Name.LocalName == "v")?.Value;
                cells.Add((string?)cell.Attribute("t") switch
                {
                    "s" => int.TryParse(value, out var index) && index >= 0 && index < strings.Count ? strings[index] : string.Empty,
                    "inlineStr" => TextOf(cell),
                    _ => value ?? string.Empty,
                });
            }

            rows.Add((int.TryParse((string?)row.Attribute("r"), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : rows.Count + 1,
                cells.ToArray()));
            // One more than allowed, for the header; the rest is reported as "too many".
            if (rows.Count > MaxRows + 1 + 100)
            {
                break;
            }
        }

        return rows;
    }

    private static string TextOf(XElement element) =>
        string.Concat(element.Descendants().Where(e => e.Name.LocalName == "t" && e.Parent?.Name.LocalName != "rPh").Select(e => e.Value));

    private static int? ColumnOf(string? reference)
    {
        var column = 0;
        foreach (var c in (reference ?? string.Empty).TakeWhile(char.IsAsciiLetterUpper).Take(3))
        {
            column = column * 26 + (c - 'A' + 1);
        }

        return column == 0 ? null : column - 1;
    }

    /// <summary>A small file can unpack to gigabytes, so the unpacked size is limited while reading.</summary>
    private static XDocument Load(ZipArchiveEntry entry)
    {
        using var source = entry.Open();
        using var buffer = new MemoryStream();
        var chunk = new byte[81920];
        int read;
        while ((read = source.Read(chunk)) > 0)
        {
            if (buffer.Length + read > MaxPartBytes)
            {
                throw new InvalidDataException("The workbook is too large.");
            }

            buffer.Write(chunk, 0, read);
        }

        buffer.Position = 0;
        using var reader = XmlReader.Create(buffer, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        return XDocument.Load(reader);
    }
}
