using System.IO.Compression;
using System.Text;
using HRM.Onboarding.Common.Files;

namespace HRM.UnitTests.Onboarding;

public class FilesTests
{
    private static UploadedFile File(string name, byte[] content) => new(name, content.Length, content);

    private static UploadedFile Csv(string text) => File("people.csv", Encoding.UTF8.GetBytes(text));

    private static UploadedFile Xlsx(string sheet, string? sharedStrings = null)
    {
        using var buffer = new MemoryStream();
        using (var archive = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            Write(archive, "xl/worksheets/sheet1.xml", sheet);
            if (sharedStrings is not null)
            {
                Write(archive, "xl/sharedStrings.xml", sharedStrings);
            }
        }

        return File("people.xlsx", buffer.ToArray());

        static void Write(ZipArchive archive, string name, string text)
        {
            using var writer = new StreamWriter(archive.CreateEntry(name).Open());
            writer.Write(text);
        }
    }

    [Fact]
    public void Csv_reads_quotes_a_byte_order_mark_and_vietnamese_headers()
    {
        var rows = PeopleSheet.Read(Csv("\uFEFFHọ và tên;Email;Chức danh\r\n\"Nguyễn; \"\"Nam\"\"\";nam@example.vn;Engineer\r\n\r\nTrần Thu Hà;;\r\n"));

        Assert.Equal(2, rows.Count);
        Assert.Equal(new PeopleRow(2, "Nguyễn; \"Nam\"", "nam@example.vn", "Engineer", null, null), rows[0]);
        Assert.Equal(new PeopleRow(4, "Trần Thu Hà", null, null, null, null), rows[1]);
    }

    [Fact]
    public void Xlsx_reads_shared_and_inline_strings_and_keeps_empty_columns()
    {
        const string ns = "xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"";
        var rows = PeopleSheet.Read(Xlsx(
            $"""
             <worksheet {ns}><sheetData>
             <row r="1"><c r="A1" t="s"><v>0</v></c><c r="B1" t="s"><v>1</v></c><c r="C1" t="s"><v>2</v></c></row>
             <row r="3"><c r="A3" t="s"><v>3</v></c><c r="C3" t="inlineStr"><is><t>Finance</t></is></c></row>
             </sheetData></worksheet>
             """,
            $"<sst {ns}><si><t>Full name</t></si><si><t>Email</t></si><si><t>Department</t></si><si><r><t>Lê Minh </t></r><r><t>Khang</t></r></si></sst>"));

        Assert.Equal(new PeopleRow(3, "Lê Minh Khang", null, null, "Finance", null), Assert.Single(rows));
    }

    [Fact]
    public void Unusable_lists_say_what_to_fix()
    {
        Assert.Throws<FormatException>(() => PeopleSheet.Read(Csv("")));
        Assert.Contains("Full name", Assert.Throws<FormatException>(() => PeopleSheet.Read(Csv("Email\na@example.vn"))).Message);
        Assert.Contains("500", Assert.Throws<FormatException>(() =>
            PeopleSheet.Read(Csv("Name\n" + string.Concat(Enumerable.Repeat("A\n", 501))))).Message);
        Assert.Throws<FormatException>(() => PeopleSheet.Read(File("people.xlsx", [0x50, 0x4B, 0x03, 0x04, 1, 2])));
        Assert.Throws<FormatException>(() => PeopleSheet.Read(Xlsx("<!DOCTYPE a [<!ENTITY b \"c\">]><worksheet>&b;</worksheet>")));
    }

    [Fact]
    public void The_type_comes_from_the_content_not_from_the_name()
    {
        Assert.Equal(UploadedFile.Pdf, File("photo.png", "%PDF-1.7"u8.ToArray()).ContentType);
        Assert.Null(File("scan.pdf", "MZ program"u8.ToArray()).ContentType);
        Assert.Null(File("macro.xlsm", [0x50, 0x4B, 0x03, 0x04]).ContentType);
        Assert.NotNull(File("scan.pdf", "MZ"u8.ToArray()).Problem(UploadedFile.Scans, "PDF, JPG or PNG"));
        Assert.Contains("10 MB", new UploadedFile("a.pdf", UploadedFile.MaxBytes + 1, []).Problem(UploadedFile.Scans, "PDF"));
        Assert.Equal("The file is empty.", File("a.pdf", []).Problem(UploadedFile.Scans, "PDF"));
    }
}
