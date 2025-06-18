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

    [CustomAuthorize(new string[] { "Student", "TPO" })]
    [HttpGet]
    public IActionResult ViewApplicationsByStudent()
    {
        return View("StudentApplication");
    }

    [HttpPost]
    public IActionResult ApplyForJob(int jobListingId)
    {
        try
        {
            var result = _jobApplicationService.SubmitJobApplicationAsync(jobListingId);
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
    public IActionResult ViewApplicationByStudentPaginated(PaginationRequestDTO paginationRequest)
    {
        try
        {
            var jobApplications = _jobApplicationService.GetPersonalApplicationsPaginated(paginationRequest);
            return PartialView("_JobApplicationByStudent", jobApplications);
        }
        catch (Exception Ex)
        {
            return Json(new { success = false, message = "Failed to load Applications" });
        }
    }

    [HttpGet]
    public IActionResult ViewApplicationsPaginated(PaginationRequestDTO paginationRequest)
    {
        try
        {
            var jobApplications = _jobApplicationService.GetApplicationsForTpoPaginated(paginationRequest);
            return PartialView("_JobApplicationsPaginated", jobApplications);
        }
        catch (Exception Ex)
        {
            return Json(new { success = false, message = "Failed to load Student Applications" });
        }
    }

    [HttpGet]
    public IActionResult GetJobApplicationDetails(int applicationId)
    {
        try
        {
            var applicationData = _jobApplicationService.GetApplicationDetails(applicationId);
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

        var justFileName = Path.GetFileName(fileName); // Only get file name, not folders

        var resumeFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "resumes");
        var fullPath = Path.Combine(resumeFolder, justFileName);

        if (!System.IO.File.Exists(fullPath))
            return NotFound("Resume not found.");
        var ext = Path.GetExtension(justFileName).ToLowerInvariant();
        if (ext != ".pdf")
            return Content("Preview not supported. Please download the file.");

        return PhysicalFile(fullPath, "application/pdf");
    }

    [HttpGet]
    public IActionResult DownloadResume(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return BadRequest("Invalid file name.");

        var sanitizedPath = fileName.Replace("/", Path.DirectorySeparatorChar.ToString());

        var resumeFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var fullPath = Path.Combine(resumeFolder, sanitizedPath);

        if (!System.IO.File.Exists(fullPath))
            return NotFound("Resume not found.");

        var contentType = "application/octet-stream"; 
        var downloadFileName = Path.GetFileName(fullPath); 
        var fileBytes = System.IO.File.ReadAllBytes(fullPath);

        return File(fileBytes, contentType, downloadFileName);
    }
}
