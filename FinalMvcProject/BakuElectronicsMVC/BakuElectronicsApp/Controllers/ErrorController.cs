using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Controllers
{
    public class ErrorController : Controller
    {
        private readonly ILogger<ErrorController> _logger;

        public ErrorController(ILogger<ErrorController> logger)
        {
            _logger = logger;
        }

        [Route("Error/{statusCode}")]
        public IActionResult HttpStatusCodeHandler(int statusCode)
        {
            var statusCodeResult = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
            string originalPath = statusCodeResult?.OriginalPath ?? HttpContext.Request.Path;

            switch (statusCode)
            {
                case 400:
                    ViewBag.ErrorMessage = "Yanlış sorğu göndərildi.";
                    _logger.LogWarning($"400 Bad Request. Path: {originalPath}");
                    return View("BadRequest");

                case 401: 
                    ViewBag.ErrorMessage = "Bu səhifəyə daxil olmaq üçün sistemə giriş etməlisiniz.";
                    _logger.LogWarning($"401 Unauthorized. Path: {originalPath}");
                    return View("Unauthorized");

                case 403:
                    ViewBag.ErrorMessage = "Bu səhifəyə daxil olmaq üçün icazəniz (rolunuz) yoxdur.";
                    _logger.LogWarning($"403 Forbidden. İstfadəçi icazəsiz yerə girməyə çalışdı. Path: {originalPath}");
                    return View("Forbidden");

                case 404:
                    ViewBag.ErrorMessage = "Axtardığınız səhifə tapılmadı.";
                    _logger.LogWarning($"404 Not Found. Path: {originalPath}");
                    return View("NotFound");

                case 500:
                default:
                    ViewBag.ErrorMessage = "Sistem xətası baş verdi.";
                    _logger.LogError($"500 Internal Server Error. Path: {originalPath}");
                    return View("Error");
            }
        }
    }
}
