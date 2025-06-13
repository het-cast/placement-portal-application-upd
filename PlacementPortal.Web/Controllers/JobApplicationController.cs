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



}
