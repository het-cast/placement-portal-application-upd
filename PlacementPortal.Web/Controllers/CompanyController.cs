using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using PlacementPortal.BLL.Constants;
using PlacementPortal.BLL.IService;
using PlacementPortal.BLL.Services;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.Web.Controllers;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class CompanyController : Controller
{
  private readonly ICompanyService _companyService;
  public CompanyController(ICompanyService companyService)
  {
    _companyService = companyService;
  }

  [CustomAuthorize(new string[] { "Student", "TPO" }, "/Company/Company")]
  [HttpGet]
  public IActionResult Company()
  {
    return View();
  }

  [HttpGet]
  public IActionResult RenderCompaniesList()
  {
    return PartialView("_CompaniesList");
  }

  [HttpGet]
  public IActionResult RenderCompanyListMainPage()
  {
    return PartialView("_CompaniesListMain");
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
  public async Task<IActionResult> AddComapanyProfile(CompanyProfileDTO companyProfile)
  {
    try
    {
      GenericReturnDTO result = await _companyService.AddCompanyProfile(companyProfile);

      return Json(new ApiResponseDTO<string>(result.Success, result.Message));
    }
    catch (Exception Ex)
    {
      return Json(new ApiResponseDTO<string>(false, CompanyProfileConst.FailedToAdd));
    }
  }

  [HttpPost]
  public async Task<IActionResult> UpdateCompanyProfile(CompanyProfileDTO companyProfile, int companyId)
  {
    try
    {
      OperationStatusViewModel result = await _companyService.UpdateCompanyProfile(companyProfile, companyId);

      return Json(new ApiResponseDTO<string>(result.Success, result.Message!));
    }
    catch (Exception Ex)
    {
      return Json(new ApiResponseDTO<string>(false, CompanyProfileConst.FailedToUpdate));
    }
  }

  [HttpPost]
  public async Task<IActionResult> AddJobListings(List<CompanyJobListingDTO> jobListings)
  {
    try
    {
      OperationStatusViewModel result = await _companyService.AddJobListings(jobListings);
      return Json(new ApiResponseDTO<string>(result.Success, result.Message!));
    }
    catch (Exception Ex)
    {
      return Json(new ApiResponseDTO<string>(false, JobListingConst.FailedToAdd));
    }
  }

  [HttpPost]
  public async Task<IActionResult> UpdateJobListings(List<CompanyJobListingDTO> jobListings)
  {
    try
    {
      OperationStatusViewModel result = await _companyService.UpdateJobListings(jobListings);
      return Json(new ApiResponseDTO<string>(result.Success, result.Message!));
    }
    catch (Exception Ex)
    {
      return Json(new ApiResponseDTO<string>(false, JobListingConst.FailedToUpdate));
    }
  }

  [HttpGet]
  public async Task<IActionResult> RenderUpdateCompanyProfile(int companyId)
  {
    CompanyProfileDTO companyData = await _companyService.GetCompanyDetailById(companyId);
    return PartialView("_AddCompanyProfile", companyData);
  }

  [HttpPost]
  public async Task<IActionResult> GetJobListings(int companyId)
  {
    List<CompanyJobListingDTO> data = await _companyService.GetCompanyJobListings(companyId);
    return Json(new { data = data });
  }

  [HttpPost]
  public async Task<IActionResult> GetCompaniesList(int pageSize, int currentPage, string searchKeyword, string sortColumn, string sortOrder, JobFiltersDTO jobSearchFilters)
  {
    try
    {
      PaginationDTO<CompanyProfileDTO>? CompanyProfiles = await _companyService.GetCompanyProfilesPaginated(currentPage, pageSize, searchKeyword, "", "asc", jobSearchFilters);
      return PartialView("_CompaniesList", CompanyProfiles);
    }
    catch (Exception)
    {
      return Json(new ApiResponseDTO<string>(false, GeneralConst.ErrorFetchingDetails));
      throw new Exception("Companies List not fetched successfully");
    }
  }

  [HttpPost]
  public async Task<IActionResult> GetJobListingsByCompany(int companyId, int pageSize, int currentPage, string searchKeyword, string sortColumn, string sortOrder, JobFiltersDTO jobSearchFilters)
  {
    try
    {
      PaginationDTO<CompanyJobListingDTO>? companyJobListings = await _companyService.GetCompanyJobListingsPaginated(companyId, currentPage, pageSize, "", "", "asc", jobSearchFilters);
      return PartialView("_CompanyJobListings", companyJobListings);
    }
    catch (Exception)
    {
      throw new Exception();
    }
  }
}

