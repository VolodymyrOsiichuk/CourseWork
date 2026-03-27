using NewsAggregator.Domain.Enums;

namespace NewsAggregator.Domain.Entities;

public class ImportLog
{
    public int Id { get; set; }

    public DateTime StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }

    public int ImportedCount { get; set; }

    public ImportStatus Status { get; set; }
}