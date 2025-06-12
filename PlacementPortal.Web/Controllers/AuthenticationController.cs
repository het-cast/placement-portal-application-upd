using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.Web.Controllers;

public class AuthenticationController : Controller
{
    private readonly IAuthenticateService _authenticateService;

    private readonly IJWTService _jWTService;

    public AuthenticationController(IAuthenticateService authenticateService, IJWTService jWTService)
    {
        _authenticateService = authenticateService;
        _jWTService = jWTService;
    }

    public IActionResult Login()
    {
        try{
            string rememberMe = Request.Cookies["RememberMe"];
            string authToken = Request.Cookies["AuthToken"];

            if (!string.IsNullOrEmpty(rememberMe) && !string.IsNullOrEmpty(authToken))
            {
                var (Email, Role) = _jWTService.ValidateToken(authToken);
                if (string.IsNullOrEmpty(Email) && string.IsNullOrEmpty(Role))
                {
                    return View();
                }

                return RedirectToAction("Student", "Student");
            }

            return View();

        }
        catch (Exception Ex)
        {
            return View();
        }
    }

    [HttpPost]
    public IActionResult AuthenticateUser(UserCredentialsDTO userCredentials, bool rememberMe)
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

                var rememberMeCookieOptions = new CookieOptions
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

                if (rememberMe)
                {
                    rememberMeCookieOptions.Expires = DateTime.UtcNow.AddDays(30);
                    Response.Cookies.Append("RememberMe", userCredentials.Email, rememberMeCookieOptions);
                }
                else
                {
                    Response.Cookies.Delete("RememberMe");
                }

                return Json(new { success = result.Success, message = result.Message, token = result.Token, redirectToUrl = Url.Action("Student", "Student") });
            }

            return Json(new { success = result.Success, message = result.Message });
        }
        catch (Exception)
        {
            return Json(new { success = false, message = "Authentication Failed ! Try Again Later" });
        }
    }

    public IActionResult LogOut(){
        try{
            if(Request.Cookies["AuthToken"] != null){
                Response.Cookies.Delete("AuthToken");
                Response.Cookies.Delete("Email");
                Response.Cookies.Delete("Role");
            }

            return RedirectToAction("Login", "Authentication"); 
        }
        catch(Exception Ex){
            return RedirectToAction("Login", "Authentication");
        }
    }

}
