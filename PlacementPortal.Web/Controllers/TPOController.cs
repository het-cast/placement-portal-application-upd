using Microsoft.AspNetCore.Mvc;

namespace PlacementPortal.Web.Controllers;

public class TPOController : Controller
{
    public TPOController()
    {
        
    }

    public IActionResult TPO(){
        return View();
    }

    public IActionResult RenderCompanyProfileForm(){
        return PartialView("_AddCompanyProfile");
    }

    public IActionResult RenderJobListingForm(){
        return PartialView("_JobListingForm");
    }


}
