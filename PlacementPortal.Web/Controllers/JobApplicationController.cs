using Microsoft.AspNetCore.Mvc;
using PlacementPortal.BLL.Constants;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.Web.Controllers;

public class JobApplicationController : Controller
{
    private readonly IJobApplicationService _jobApplicationService;

    public JobApplicationController(IJobApplicationService jobApplicationService)
    {
        _jobApplicationService = jobApplicationService;

    }

    public IActionResult ViewApplications()
    {
        return View("JobApplications");
    }

    public IActionResult ApplyForJob(int jobListingId)
    {
        try
        {
            var result = _jobApplicationService.SubmitJobApplicationAsync(jobListingId);
            return Json(new ApiResponseDTO<string>(result.Success, result.Message!));
        }
        catch (Exception Ex)
        {
            return Json(new ApiResponseDTO<string>(false, JobApplicationConst.FailedToApply));
        }
    }

    public IActionResult ViewApplicationsByStudent()
    {

        return View("StudentApplication");
    }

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

    public IActionResult PreviewResume(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return BadRequest("Invalid file name.");

        // Decode once for correct value from URL
        fileName = Uri.UnescapeDataString(fileName);

        // ✅ Remove any path prefix like "resumes/"
        var justFileName = Path.GetFileName(fileName); // Only get file name, not folders

        var resumeFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "resumes");
        var fullPath = Path.Combine(resumeFolder, justFileName);

        if (!System.IO.File.Exists(fullPath))
            return NotFound("Resume not found.");

        // Only preview PDFs
        var ext = Path.GetExtension(justFileName).ToLowerInvariant();
        if (ext != ".pdf")
            return Content("Preview not supported. Please download the file.");

        return PhysicalFile(fullPath, "application/pdf");
    }

    public IActionResult DownloadResume(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return BadRequest("Invalid file name.");

        // Clean path (e.g., resumes/RUTURAJ_resume.pdf)
        var sanitizedPath = fileName.Replace("/", Path.DirectorySeparatorChar.ToString());

        var resumeFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var fullPath = Path.Combine(resumeFolder, sanitizedPath);

        if (!System.IO.File.Exists(fullPath))
            return NotFound("Resume not found.");

        var contentType = "application/octet-stream"; // generic download
        var downloadFileName = Path.GetFileName(fullPath); // extract actual file name
        var fileBytes = System.IO.File.ReadAllBytes(fullPath);

        return File(fileBytes, contentType, downloadFileName);
    }
}
