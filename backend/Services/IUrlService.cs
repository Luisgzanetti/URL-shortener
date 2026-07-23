using backend.Models;

namespace backend.Services;

public interface IUrlService
{
    IEnumerable<ShortenedUrl> GetAllUrls();
}
