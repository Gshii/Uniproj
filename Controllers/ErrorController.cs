using Microsoft.AspNetCore.Mvc;

namespace DbWebApplication.Controllers;

public class ErrorController : Controller
{
    [Route("Error")]
    public IActionResult Error()
    {
        var statusCode = HttpContext.Response.StatusCode;

        ViewBag.StatusCode = statusCode;

        return View("Error");
    }
}