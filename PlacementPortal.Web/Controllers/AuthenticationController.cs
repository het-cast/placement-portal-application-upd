using Microsoft.AspNetCore.Mvc;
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

    public IActionResult Login(){
        return View();
    }

    [HttpPost]
    public IActionResult AuthenticateUser(UserCredentialsDTO userCredentials){
        return View();
    }
}
