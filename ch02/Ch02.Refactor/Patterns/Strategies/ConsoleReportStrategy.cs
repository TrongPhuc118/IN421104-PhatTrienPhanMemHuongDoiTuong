using System.Text;

namespace EduHub.Ch02.Patterns.Strategies;

public class ConsoleReportStrategy : IReportStrategy
{
    public string Format(IReadOnlyList<ClubReportRow> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== Club Report ===");
        foreach (var row in rows)
        {
            sb.AppendLine($"Club: {row.ClubName} | Members: {row.MemberCount}");
        }
        return sb.ToString().TrimEnd();
    }
}
