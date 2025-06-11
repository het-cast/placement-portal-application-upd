using Microsoft.AspNetCore.Mvc;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.Web.Controllers;

public class TPOController : Controller
{

     private readonly ICompanyService _companyService;

    public TPOController(ICompanyService companyService)
    {
        _companyService = companyService;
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

    public IActionResult AddComapanyProfile(CompanyProfileDTO companyProfile){
        var result = _companyService.AddCompanyProfile(companyProfile);

        return Json(new { success = result.Success , message = result.Message, companyId = result.Data});
    }


}
