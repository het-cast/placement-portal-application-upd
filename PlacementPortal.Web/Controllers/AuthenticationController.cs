using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.Web.Controllers;

public class AuthenticationController : Controller
{
    private readonly IAuthenticateService _authenticateService;

    public AuthenticationController(IAuthenticateService authenticateService)
    {
        _authenticateService = authenticateService;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult AuthenticateUser(UserCredentialsDTO userCredentials)
    {
        try
        {
            var result = _authenticateService.AuthenticateUser(userCredentials);

            if (result.Success)
            {
                var authCookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddDays(1),
                    IsEssential = true
                };
                var email = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                };

                var role = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                };
                Response.Cookies.Append("AuthToken", result.Token, authCookieOptions);

                Response.Cookies.Append("Email", result.Email.ToLower().Trim(), authCookieOptions);

                Response.Cookies.Append("Role", result.Role ?? "Student", authCookieOptions);

                return Json(new { success = result.Success, message = result.Message, token = result.Token, redirectToUrl = Url.Action("Student", "Student") });
            }

            return Json(new { success = result.Success, message = result.Message });
        }
        catch (Exception)
        {
            return Json(new { success = false, message = "Authentication Failed ! Try Again Later" });
        }
    }
}
