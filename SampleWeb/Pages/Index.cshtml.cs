using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SampleWeb.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    public void OnGet([FromQuery] string? lang)
    {
        // Set language from query parameter or default to Vietnamese
        var language = lang ?? "vi";
        
        // Validate language
        if (language != "vi" && language != "en")
        {
            language = "vi";
        }
        
        HttpContext.Items["language"] = language;
    }
}