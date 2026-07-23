using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UrlsController : ControllerBase
{
    private readonly IUrlService _urlService;

    // Injecting IUrlService via Dependency Injection
    public UrlsController(IUrlService urlService)
    {
        _urlService = urlService;
    }

    /// <summary>
    /// GET api/urls
    /// Retrieves all shortened URLs.
    /// </summary>
    [HttpGet]
    public ActionResult<IEnumerable<ShortenedUrl>> GetAll()
    {
        var urls = _urlService.GetAllUrls();
        return Ok(urls);
    }
}
