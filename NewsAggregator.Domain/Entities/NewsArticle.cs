namespace NewsAggregator.Domain.Entities;

public class NewsArticle
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;

    public DateTime PublishedAt { get; set; }

    public int SourceId { get; set; }
    public NewsSource Source { get; set; } = null!;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}