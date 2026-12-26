using System.Text;

namespace EduHub.Ch02.Patterns.Strategies;

public class CsvReportStrategy : IReportStrategy
{
    public string Format(IReadOnlyList<ClubReportRow> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ClubName,MemberCount");
        foreach (var row in rows)
        {
            sb.AppendLine($"{EscapeCsv(row.ClubName)},{row.MemberCount}");
        }
        return sb.ToString().TrimEnd();
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
