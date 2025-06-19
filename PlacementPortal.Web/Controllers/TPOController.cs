using Microsoft.AspNetCore.Mvc;
using PlacementPortal.BLL.Constants;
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
    public async Task<IActionResult> AddComapanyProfile(CompanyProfileDTO companyProfile)
    {
        try
        {
            GenericReturnDTO result = await _companyService.AddCompanyProfile(companyProfile);

            return Json(new { success = result.Success, message = result.Message, companyId = result.Data });
        }
        catch (Exception)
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
            return Json(new { success = result.Success, message = result.Message });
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
            return Json(new { success = result.Success, message = result.Message });
        }
        catch (Exception)
        {
            return Json(new ApiResponseDTO<string>(false, JobListingConst.FailedToAdd));
        }
    }

    // [HttpPost]
    // public async Task<IActionResult> UpdateJobListings(List<CompanyJobListingDTO> jobListings)
    // {
    //     try
    //     {
    //         OperationStatusViewModel result = await _companyService.UpdateJobListings(jobListings);
    //         return Json(new { success = result.Success, message = result.Message });
    //     }
    //     catch(Exception)
    //     {
    //         return Json(new ApiResponseDTO<string>(false, JobListingConst.FailedToUpdate));
    //     }
    // }

    [HttpGet]
    public IActionResult RenderCompaniesList()
    {
        return PartialView("_CompaniesList");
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
        try
        {
            List<CompanyJobListingDTO> jobListingData = await _companyService.GetCompanyJobListings(companyId);
            return Json(new { data = jobListingData });
        }
        catch (Exception)
        {
            return Json(new ApiResponseDTO<string>(false, GeneralConst.ErrorFetchingDetails));
        }
    }
}
