using Microsoft.AspNetCore.Mvc;
using PlacementPortal.BLL.IService;
using PlacementPortal.BLL.Services;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.Web.Controllers;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class TPOController : Controller
{

    private readonly ICompanyService _companyService;

    public TPOController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    [CustomAuthorize(new string[] { "TPO" }, "/Company/Company")]
    [HttpGet]
    public IActionResult TPO()
    {
        return View();
    }

    [HttpGet]
    public IActionResult RenderCompanyProfileForm()
    {
        return PartialView("_AddCompanyProfile");
    }

    [HttpGet]
    public IActionResult RenderJobListingForm()
    {
        return PartialView("_JobListingForm");
    }

    [HttpPost]
    public IActionResult AddComapanyProfile(CompanyProfileDTO companyProfile)
    {
        var result = _companyService.AddCompanyProfile(companyProfile);

        return Json(new { success = result.Success, message = result.Message, companyId = result.Data });
    }

    [HttpPost]
    public IActionResult UpdateCompanyProfile(CompanyProfileDTO companyProfile, int companyId){
        var result = _companyService.UpdateCompanyProfile(companyProfile, companyId);
        
        return Json(new { success = result.Success , message = result.Message});
    }

    [HttpPost]
    public IActionResult AddJobListings(List<CompanyJobListingDTO> jobListings)
    {
        var result = _companyService.AddJobListings(jobListings);
        return Json(new { success = result.Success, message = result.Message });
    }

    [HttpPost]
    public IActionResult UpdateJobListings(List<CompanyJobListingDTO> jobListings){
        var result = _companyService.UpdateJobListings(jobListings);
        return Json(new { success = result.Success, message = result.Message });
    }

    [HttpGet]
    public IActionResult RenderCompaniesList()
    {
        return PartialView("_CompaniesList");
    }

    [HttpGet]
    public IActionResult RenderUpdateCompanyProfile(int companyId)
    {
        var companyData = _companyService.GetCompanyDetailById(companyId);
        return PartialView("_AddCompanyProfile", companyData);
    }

    [HttpPost]
    public IActionResult GetJobListings(int companyId){
        var data = _companyService.GetCompanyJobListings(companyId);
        return Json(new {data = data});
    }
}
