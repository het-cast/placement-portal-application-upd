using Microsoft.AspNetCore.Mvc;
using PlacementPortal.BLL.Constants;
using PlacementPortal.BLL.IService;
using PlacementPortal.BLL.Services;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.Web.Controllers;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class JobApplicationController : Controller
{
    private readonly IJobApplicationService _jobApplicationService;

    public JobApplicationController(IJobApplicationService jobApplicationService)
    {
        _jobApplicationService = jobApplicationService;

    }

    [CustomAuthorize(new string[] { "TPO" })]
    [HttpGet]
    public IActionResult ViewApplications()
    {
        return View("JobApplications");
    }

    [CustomAuthorize(new string[] { "Student"})]
    [HttpGet]
    public IActionResult ViewApplicationsByStudent()
    {
        return View("StudentApplication");
    }

    [HttpPost]
    public async Task<IActionResult> ApplyForJob(int jobListingId)
    {
        try
        {
            OperationStatusViewModel result = await _jobApplicationService.SubmitJobApplicationAsync(jobListingId);
            return Json(new ApiResponseDTO<string>(result.Success, result.Message!));
        }
        catch (Exception ex)
        {
            if (ex.Message == CustomExceptionConst.StudentRegistrationInComplete)
            {
                return RedirectToAction("Student", "Student");
            }

            return Json(new ApiResponseDTO<string>(false, JobApplicationConst.FailedToApply));
        }
    }

    [HttpGet]    
    public async Task<IActionResult> ViewApplicationByStudentPaginated(PaginationRequestDTO paginationRequest)
    {
        try
        {
            PaginationDTO<StudentJobApplicationDTO> jobApplications = await _jobApplicationService.GetPersonalApplicationsPaginatedEnhanced(paginationRequest);
            return PartialView("_JobApplicationByStudent", jobApplications);
        }
        catch (Exception)
        {
            return Json(new { success = false, message = "Failed to load Applications" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> ViewApplicationsPaginated(PaginationRequestDTO paginationRequest, int statusFilter)
    {
        try
        {
            PaginationDTO<StudentJobApplicationDTO> jobApplications = await _jobApplicationService.GetApplicationsForTpoPaginated(paginationRequest, statusFilter);
            return PartialView("_JobApplicationsPaginated", jobApplications);
        }
        catch (Exception)
        {
            return Json(new { success = false, message = "Failed to load Student Applications" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetJobApplicationDetails(int applicationId)
    {
        try
        {
            JobApplicationDataDTO applicationData = await _jobApplicationService.GetApplicationDetails(applicationId);
            return PartialView("_ApplicationDetails", applicationData);
        }
        catch (Exception Ex)
        {
            return Json(new { success = false, message = "Failed to load Application Details" });
        }
    }

    [HttpGet]
    public IActionResult PreviewResume(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return BadRequest("Invalid file name.");

        fileName = Uri.UnescapeDataString(fileName);

        string justFileName = Path.GetFileName(fileName); // Only get file name, not folders

        string resumeFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "resumes");
        string fullPath = Path.Combine(resumeFolder, justFileName);

        if (!System.IO.File.Exists(fullPath))
            return NotFound("Resume not found.");
        string ext = Path.GetExtension(justFileName).ToLowerInvariant();
        if (ext != ".pdf")
            return Content("Preview not supported. Please download the file.");

        return PhysicalFile(fullPath, "application/pdf");
    }

    [HttpGet]
    public IActionResult DownloadResume(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return BadRequest("Invalid file name.");

        string sanitizedPath = fileName.Replace("/", Path.DirectorySeparatorChar.ToString());

        string resumeFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        string fullPath = Path.Combine(resumeFolder, sanitizedPath);

        if (!System.IO.File.Exists(fullPath))
            return NotFound("Resume not found.");

        string contentType = "application/octet-stream"; 
        string downloadFileName = Path.GetFileName(fullPath); 
        byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

        return File(fileBytes, contentType, downloadFileName);
    }
}
