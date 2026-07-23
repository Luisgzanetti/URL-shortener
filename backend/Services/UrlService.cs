using backend.Models;

namespace backend.Services;

public class UrlService : IUrlService
{
    // In-memory list to store shortened URLs (simulating database persistence)
    private readonly List<ShortenedUrl> _urls = new()
    {
        new ShortenedUrl
        {
            Id = Guid.NewGuid(),
            OriginalUrl = "https://github.com/Luisgzanetti/URL-shortener",
            ShortCode = "gh-repo",
            CreatedAt = DateTime.UtcNow,
            ClickCount = 5
        },
        new ShortenedUrl
        {
            Id = Guid.NewGuid(),
            OriginalUrl = "https://dotnet.microsoft.com",
            ShortCode = "dotnet",
            CreatedAt = DateTime.UtcNow,
            ClickCount = 0
        }
    };

    public IEnumerable<ShortenedUrl> GetAllUrls()
    {
        return _urls;
    }
}
