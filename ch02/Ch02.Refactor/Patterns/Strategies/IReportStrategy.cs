namespace EduHub.Ch02.Patterns.Strategies;

public record ClubReportRow(string ClubName, int MemberCount);

public interface IReportStrategy
{
    string Format(IReadOnlyList<ClubReportRow> rows);
}
