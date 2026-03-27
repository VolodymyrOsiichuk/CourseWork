using NewsAggregator.Domain.Enums;

namespace NewsAggregator.Domain.Entities;

public class NewsSource
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public NewsSourceType Type { get; set; }
    public bool IsActive { get; set; }

    public ICollection<NewsArticle> NewsArticles { get; set; } = new List<NewsArticle>();
}