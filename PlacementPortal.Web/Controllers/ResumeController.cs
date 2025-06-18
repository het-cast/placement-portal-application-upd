using Microsoft.AspNetCore.Mvc;
using PlacementPortal.BLL.IService;
using PlacementPortal.BLL.Services;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.Web.Controllers;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class ResumeController : Controller
{
  private readonly IResumeService _resumeService;
  public ResumeController(IResumeService resumeService)
  {
    _resumeService = resumeService;
  }

  [CustomAuthorize(new string[] { "TPO" })]
  [HttpGet]
  public IActionResult Resume()
  {
    return View();
  }

  [HttpPost]
  public async Task<IActionResult> GetResumesPaginated(PaginationRequestDTO paginationRequest)
  {
    try
    {
      PaginationDTO<ResumeUploadDTO> resumes = await _resumeService.GetResumesPaginated(paginationRequest);
      return PartialView("_ResumeList", resumes);
    }
    catch (Exception)
    {
      return Json(new ApiResponseDTO<string>(false, "Error in fetching resume list."));
    }
  }

}
