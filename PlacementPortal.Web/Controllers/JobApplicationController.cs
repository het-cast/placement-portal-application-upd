using Microsoft.AspNetCore.Mvc;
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

    public IActionResult ApplyForJob(int jobListingId){
        var result = _jobApplicationService.SubmitJobApplicationAsync(jobListingId);
        return Json(new { success = result.Success, message = result.Message});
    }

    public IActionResult ViewApplicationsByStudent(){
        
        return View("StudentApplication");
    }

    public IActionResult ViewApplicationByStudentPaginated(PaginationRequestDTO paginationRequest){
        var jobApplications = _jobApplicationService.GetPersonalApplicationsPaginated(paginationRequest);
        return PartialView("_JobApplicationByStudent", jobApplications);
    }

    public IActionResult ViewApplications(){
        return View("JobApplications");
    }

    public IActionResult ViewApplicationsPaginated(PaginationRequestDTO paginationRequest){
        var jobApplications = _jobApplicationService.GetApplicationsForTpoPaginated(paginationRequest);
        return PartialView("_JobApplicationsPaginated", jobApplications);
    }

    public IActionResult GetJobApplicationDetails(int applicationId){
        var applicationData = _jobApplicationService.GetApplicationDetails(applicationId);
        return PartialView("_ApplicationDetails", applicationData);
    }

//     public IActionResult PreviewResume(string fileName)
// {
//     if (string.IsNullOrWhiteSpace(fileName))
//         return BadRequest("Invalid file name.");

//     // Decode URL-encoded string (optional if .NET handles it automatically)
//     fileName = Uri.UnescapeDataString(fileName);

//     // Clean path from unwanted prefixes or slashes
//     fileName = fileName.Replace("resumes/", "")
//                        .Replace("resumes\\", "")
//                        .Replace("\\", "/");

//     var resumeFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "resumes");
//     var fullPath = Path.Combine(resumeFolder, fileName);

//     if (!System.IO.File.Exists(fullPath))
//         return NotFound("Resume not found.");

//     var contentType = "application/octet-stream";
//     var ext = Path.GetExtension(fileName).ToLower();
//     if (ext == ".pdf") contentType = "application/pdf";
//     else if (ext == ".docx") contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
//     else if (ext == ".doc") contentType = "application/msword";

//     return PhysicalFile(fullPath, contentType);
// }

//    public IActionResult PreviewResume(string fileName)
// {
//     if (string.IsNullOrWhiteSpace(fileName))
//         return BadRequest("Invalid file name.");

//     // Decode any double-encoded URL components (e.g., %252F)
//     fileName = Uri.UnescapeDataString(fileName);

//     // ✅ Ensure only filename remains, remove any path-like prefix
//     var justFileName = Path.GetFileName(fileName); // Only get filename

//     var resumeFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "resumes");
//     var fullPath = Path.Combine(resumeFolder, justFileName);

//     if (!System.IO.File.Exists(fullPath))
//         return NotFound("Resume not found.");

//     var ext = Path.GetExtension(justFileName).ToLowerInvariant();
//     var contentType = ext switch
//     {
//         ".pdf" => "application/pdf",
//         ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
//         ".doc" => "application/msword",
//         _ => "application/octet-stream"
//     };

//     // ✅ Preview PDF
//     if (ext == ".pdf")
//     {
//         return PhysicalFile(fullPath, contentType);
//     }

//     // ✅ Preview DOC/DOCX via Office Online Viewer
//     // Replace below domain with your actual domain name in production
//     var resumeUrl = $"https://yourdomain.com/uploads/resumes/{Uri.EscapeDataString(justFileName)}";
//     return Redirect($"https://view.officeapps.live.com/op/embed.aspx?src={resumeUrl}");
// }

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
