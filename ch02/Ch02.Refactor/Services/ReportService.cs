using EduHub.Ch02.Logging;
using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

public class ReportService
{
    private readonly IClubRepository _repository;
    private readonly IAppLogger _logger;

    public ReportService(IClubRepository repository, IAppLogger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public string Generate(IReportStrategy strategy)
    {
        var rows = _repository.GetAll()
            .Select(club => new ClubReportRow(club.Name, _repository.GetMembers(club.Id).Count))
            .ToList();

        _logger.Log($"Report generated for {rows.Count} club(s) using {strategy.GetType().Name}");
        return strategy.Format(rows);
    }
}
