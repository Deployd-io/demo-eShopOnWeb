using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace Microsoft.eShopWeb.Web.Pages;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class ErrorModel : PageModel
{
	private static readonly Microsoft.Extensions.Logging.ILogger _logger = Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance;
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    public void OnGet()
    {
		_logger.LogDebug(">>> Entering OnGet()");
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
		_logger.LogDebug("OnGet(): RequestId → {RequestId}", RequestId);
    _logger.LogDebug("<<< Exiting OnGet()");
    }
}
