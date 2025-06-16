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


  public IActionResult RenderCompaniesList()
  {
    return PartialView("_CompaniesList");
  }

  public IActionResult RenderCompanyListMainPage()
  {
    try
    {
      return PartialView("_CompaniesListMain");
    }
    catch (Exception Ex)
    {
      return RedirectToAction("Company");
    }
  }

  public IActionResult RenderCompanyProfileForm()
  {
    try
    {
      return PartialView("_AddCompanyProfile");
    }
    catch (Exception Ex)
    {
      return RedirectToAction("Company");
    }
  }

  public IActionResult RenderJobListingForm()
  {
    try
    {
      return PartialView("_JobListingForm");
    }
    catch (Exception Ex)
    {
      return RedirectToAction("Company");
    }
  }

  public async Task<IActionResult> AddComapanyProfile(CompanyProfileDTO companyProfile)
  {

    try
    {
      var result = _companyService.AddCompanyProfile(companyProfile);

      return Json(new { success = result.Success, message = result.Message, companyId = result.Data });
    }
    catch (Exception Ex)
    {
      return Json(new { success = false, message = "Company Profile was not added" });
    }


  }

  public IActionResult UpdateCompanyProfile(CompanyProfileDTO companyProfile, int companyId)
  {
    try
    {
      var result = _companyService.UpdateCompanyProfile(companyProfile, companyId);

      return Json(new { success = result.Success, message = result.Message });
    }
    catch (Exception Ex)
    {
      return Json(new { success = false, message = "Company Profile was not updated" });
    }
  }

  [HttpPost]
  public IActionResult AddJobListings(List<CompanyJobListingDTO> jobListings)
  {
    try
    {
      var result = _companyService.AddJobListings(jobListings);
      return Json(new { success = result.Success, message = result.Message });
    }
    catch (Exception Ex)
    {
      return Json(new { success = false, message = "Job listings were not added" });
    }
  }

  public IActionResult UpdateJobListings(List<CompanyJobListingDTO> jobListings)
  {
    try
    {
      var result = _companyService.UpdateJobListings(jobListings);
      return Json(new { success = result.Success, message = result.Message });
    }
    catch (Exception Ex)
    {
      return Json(new { success = false, message = "Job listings were not updated" });
    }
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

  [HttpPost]
  public IActionResult GetCompaniesList(int pageSize, int currentPage, string searchKeyword, string sortColumn, string sortOrder, JobFiltersDTO jobSearchFilters)
  {
    try
    {
      var CompanyProfiles = _companyService.GetCompanyProfilesPaginated(currentPage, pageSize, searchKeyword, "", "asc", jobSearchFilters);
      return PartialView("_CompaniesList", CompanyProfiles);
    }
    catch (Exception Ex)
    {
      return RedirectToAction("Company", "Company");
      throw new Exception("Companies List not fetched successfully");
    }
  }

  [HttpPost]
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

