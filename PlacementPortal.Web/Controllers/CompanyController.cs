using Microsoft.AspNetCore.Mvc;
using PlacementPortal.BLL.Constants;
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

  public IActionResult AddComapanyProfile(CompanyProfileDTO companyProfile)
  {

    try
    {
      var result = _companyService.AddCompanyProfile(companyProfile);

      return Json(new ApiResponseDTO<string>(result.Success, result.Message));
    }
    catch (Exception Ex)
    {
      return Json(new ApiResponseDTO<string>(false, CompanyProfileConst.FailedToAdd));
    }
  }

  public IActionResult UpdateCompanyProfile(CompanyProfileDTO companyProfile, int companyId)
  {
    try
    {
      var result = _companyService.UpdateCompanyProfile(companyProfile, companyId);

      return Json(new ApiResponseDTO<string>(result.Success, result.Message!));
    }
    catch (Exception Ex)
    {
      return Json(new ApiResponseDTO<string>(false, CompanyProfileConst.FailedToUpdate));
    }
  }

  [HttpPost]
  public IActionResult AddJobListings(List<CompanyJobListingDTO> jobListings)
  {
    try
    {
      var result = _companyService.AddJobListings(jobListings);
      return Json(new ApiResponseDTO<string>(result.Success, result.Message!));
    }
    catch (Exception Ex)
    {
      return Json(new ApiResponseDTO<string>(false, JobListingConst.FailedToAdd));
    }
  }

  public IActionResult UpdateJobListings(List<CompanyJobListingDTO> jobListings)
  {
    try
    {
      var result = _companyService.UpdateJobListings(jobListings);
      return Json(new ApiResponseDTO<string>(result.Success, result.Message!));
    }
    catch (Exception Ex)
    {
      return Json(new ApiResponseDTO<string>(false, JobListingConst.FailedToUpdate));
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

