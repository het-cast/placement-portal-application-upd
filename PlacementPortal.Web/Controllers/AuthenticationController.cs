using System.Net;
using System.Security.Permissions;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using PlacementPortal.BLL.Helper;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.Web.Controllers;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class AuthenticationController : Controller
{
    private readonly IAuthenticateService _authenticateService;

    private readonly IJWTService _jWTService;

    private readonly EmailHelper emailHelper;

    public AuthenticationController(IAuthenticateService authenticateService, IJWTService jWTService, EmailHelper emailHelper)
    {
        _authenticateService = authenticateService;
        _jWTService = jWTService;
        this.emailHelper = emailHelper;
    }

    [HttpGet]
    public IActionResult Login()
    {
        try
        {
            string rememberMe = Request.Cookies["RememberMe"];
            string authToken = Request.Cookies["AuthToken"];

            if (!string.IsNullOrEmpty(rememberMe) && !string.IsNullOrEmpty(authToken))
            {
                (string Email, string Role) = _jWTService.ValidateToken(authToken);
                if (string.IsNullOrEmpty(Email) && string.IsNullOrEmpty(Role))
                {
                    return View();
                }

                return RedirectToAction("Student", "Student");
            }

            return View();

        }
        catch (Exception)
        {
            return View();
        }
    }

    [HttpGet]
    public IActionResult AddStudent()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddStudentCredentials(AddRegisterStudentDTO addRegisterStudent)
    {
        try
        {
            OperationStatusViewModel result = await _authenticateService.AddStudentCredentials(addRegisterStudent);
            return Json(new ApiResponseDTO<string>(result.Success, result.Message));
        }
        catch (Exception ex)
        {
            return Json(new ApiResponseDTO<string>(false, "User Credentials not added successfully"));
        }
    }

    [HttpPost]
    public async Task<IActionResult> AuthenticateUser(UserCredentialsDTO userCredentials, bool rememberMe)
    {
        try
        {
            AuthenticationResultViewModel result = await _authenticateService.AuthenticateUser(userCredentials);

            if (result.Success)
            {
                CookieOptions authCookieOptions = new()
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddDays(1),
                    IsEssential = true
                };
                CookieOptions email = new()
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                };

                CookieOptions rememberMeCookieOptions = new()
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                };

                CookieOptions role = new()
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

    [HttpGet]
    public IActionResult LogOut()
    {
        try
        {
            if (Request.Cookies["AuthToken"] != null)
            {
                Response.Cookies.Delete("AuthToken");
                Response.Cookies.Delete("Email");
                Response.Cookies.Delete("Role");
            }

            return RedirectToAction("Login", "Authentication");
        }
        catch (Exception Ex)
        {
            return RedirectToAction("Login", "Authentication");
        }
    }

    [HttpGet]
    public IActionResult ForgotPassword(string email)
    {

        if (!string.IsNullOrEmpty(email))
        {
            email = string.IsNullOrWhiteSpace(email) ? string.Empty : email.Trim().ToLower();
        }
        return View("ForgotPassword", new ForgotPasswordViewModel() { Email = email });
    }

    [HttpPost]
    public async Task<IActionResult> ForgotPasswordPost(string email)
    {
        try
        {
            email = email.Trim().ToLower();

            if (string.IsNullOrEmpty(email))
            {
                TempData["ErrorMessage"] = "No Email found";
                return RedirectToAction("ForgotPassword");
            }

            bool userExists = await _authenticateService.CheckUserExistsByEmail(email);

            if (!userExists)
            {
                TempData["ErrorMessage"] = "User Does not exist with this email";
                return RedirectToAction("Login");
            }

            string token = _jWTService.GenerateJwtToken(email, "User", 1440);

            string? resetUrl = Url.Action("ResetPassword", "Authentication", new
            {
                email = email,
                token = token
            }, Request.Scheme);

            string htmlMessage = $@" 
                                    <div style='background-color: #0066a7; height: 100px; display: flex;justify-content:center; gap-2;          align-items:center ' class=''> 
                                    <h2 style='color:white;'>Placement Portal Application</h2> 
                                    </div> 
                                    <div class='m-3'> 
                                    <p>Please click <a href='{HttpUtility.HtmlEncode(resetUrl)}'>here</a> to reset your account Password</p>
                                    <p>If you encounter any issues or have any questions, please do not hesitate to contact our support team.</p>
                                    <p><span style='color: orange;'>Important Note:</span> For security reasons, the link will expire in 24 hours. If you did not request a password reset, please ignore this email or contact our support team immediately</p>
                                    </div>";

            bool emailSent = await emailHelper.SendEmailAsync(email, "Password Reset Request", htmlMessage);

            if (emailSent)
            {
                TempData["SuccessMessage"] = "Password reset Link sent successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to send email. Please try again.";
            }

            return RedirectToAction("Login");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "An unexpected error occurred. Please try again later.";
            return RedirectToAction("ForgotPassword");
        }
    }

    [HttpGet]
    public async Task<IActionResult> ResetPassword(string email, string token)
    {
        (string emailFromToken, string role) = _jWTService.ValidateToken(token);

        if (email != emailFromToken)
        {
            TempData["ErrorMessage"] = "Email Mismatch, Please Try Again later!";
            return RedirectToAction("ForgotPassword");
        };

        if (!string.IsNullOrEmpty(email))
        {
            email = WebUtility.UrlDecode(email.Trim().ToLower());
        }
        else
        {
            email = "";
        }
        PasswordResetDTO resetData = new() { Email = email };

        return View("ResetPassword", resetData);
    }

    [HttpPost]
    public async Task<IActionResult> ResetPasswordPost(PasswordResetDTO passwordResetDTO)
    {
        try
        {
            OperationStatusViewModel result = await _authenticateService.ResetPassword(passwordResetDTO);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Password Changed Successfully";
            }
            TempData["ErrorMessage"] = "Password not changed Successfully!";

            return RedirectToAction("Login");
        }
        catch (Exception Ex)
        {
            TempData["ErrorMessage"] = "Password not changed Successfully!";

            return RedirectToAction("ResetPassword", new { email = passwordResetDTO.Email });
        }
    }
}
