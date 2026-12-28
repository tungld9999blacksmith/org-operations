using System.Globalization;
using System.Text;

namespace HRM.Offboarding.Common;

/// <summary>The CSV file for Payroll. V1 exports a file; a direct connection depends on D-OFB-05.</summary>
internal static class SettlementFile
{
    public static byte[] Build(OffboardingProcess process, Leaver leaver, IEnumerable<SettlementLine> lines)
    {
        var text = new StringBuilder("case_code,employee_id,employee_name,last_working_day,payment_due_date,kind,value,unit,source\r\n");
        foreach (var line in lines)
        {
            text.AppendJoin(',',
                Cell(process.Code), leaver.EmployeeId.ToString(CultureInfo.InvariantCulture), Cell(leaver.FullName), Date(process.LastWorkingDay),
                Date(process.PaymentDueDate), ApiNames.Of(line.Kind), line.Value.ToString("0.##", CultureInfo.InvariantCulture), Cell(line.Unit),
                Cell(line.Source)).Append("\r\n");
        }

        // With a byte order mark, so that Excel shows Vietnamese names correctly.
        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(text.ToString())];
    }

    private static string Date(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Quoted. A leading apostrophe stops a spreadsheet from running typed text as a formula.</summary>
    private static string Cell(string value)
    {
        var safe = value.Length > 0 && "=+-@\t\r".Contains(value[0], StringComparison.Ordinal) ? $"'{value}" : value;
        return $"\"{safe.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";
    }
}
