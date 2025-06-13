using Microsoft.AspNetCore.Mvc;
using PlacementPortal.BLL.IService;
using PlacementPortal.BLL.Services;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.Web.Controllers;

public class CompanyController : Controller
{
  private readonly ICompanyService _companyService;
  public CompanyController(ICompanyService companyService)
  {
    _companyService = companyService;
  }

  [CustomAuthorize(new string[] { "Student", "TPO" }, "/Company/Company")]
  public IActionResult Company()
  {
    return View();
  }

  public IActionResult RenderCompanyListMainPage(){
    return PartialView("_CompaniesListMain");
  }

  public IActionResult RenderCompanyProfileForm()
  {
    return PartialView("_AddCompanyProfile");
  }

  public IActionResult RenderJobListingForm()
  {
    return PartialView("_JobListingForm");
  }

  public IActionResult AddComapanyProfile(CompanyProfileDTO companyProfile)
  {
    var result = _companyService.AddCompanyProfile(companyProfile);

    return Json(new { success = result.Success, message = result.Message, companyId = result.Data });
  }

  public IActionResult UpdateCompanyProfile(CompanyProfileDTO companyProfile, int companyId)
  {
    var result = _companyService.UpdateCompanyProfile(companyProfile, companyId);

    return Json(new { success = result.Success, message = result.Message });
  }

  [HttpPost]
  public IActionResult AddJobListings(List<CompanyJobListingDTO> jobListings)
  {
    var result = _companyService.AddJobListings(jobListings);
    return Json(new { success = result.Success, message = result.Message });
  }

  public IActionResult UpdateJobListings(List<CompanyJobListingDTO> jobListings)
  {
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
  public IActionResult GetJobListings(int companyId)
  {
    var data = _companyService.GetCompanyJobListings(companyId);
    return Json(new { data = data });
  }

  public IActionResult GetCompaniesList(int pageSize, int currentPage, string searchKeyword, string sortColumn, string sortOrder, JobFiltersDTO jobSearchFilters)
  {
    try
    {
      var CompanyProfiles = _companyService.GetCompanyProfilesPaginated(currentPage, pageSize, searchKeyword, "", "asc", jobSearchFilters);
      return PartialView("_CompaniesList", CompanyProfiles);
    }
    catch(Exception Ex){
      return RedirectToAction("Company", "Company");
      throw new Exception("Companies List not fetched successfully");
    }
  }

  
  public IActionResult GetJobListingsByCompany(int companyId, int pageSize, int currentPage, string searchKeyword, string sortColumn, string sortOrder, JobFiltersDTO jobSearchFilters)
  {
    try
    {

      var companyJobListings = _companyService.GetCompanyJobListingsPaginated(companyId, currentPage, pageSize, "", "", "asc", jobSearchFilters);
      return PartialView("_CompanyJobListings", companyJobListings);
    }
    catch (Exception Ex)
    {
      throw new Exception();
    }
  }
}

