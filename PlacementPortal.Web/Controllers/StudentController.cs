using Microsoft.AspNetCore.Mvc;
using PlacementPortal.BLL.Helper;
using PlacementPortal.BLL.IService;
using PlacementPortal.BLL.Services;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.Web.Controllers;


[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class StudentController : Controller
{

  private readonly IStudentService _studentService;

  private readonly IResumeService _resumeService;

  public StudentController(IStudentService studentService, IResumeService resumeService)
  {
    _studentService = studentService;
    _resumeService = resumeService;
  }

  [CustomAuthorize(new string[] { "Student", "TPO" }, "/Student/Student", "/Company/Company")]
  [HttpGet]
  public IActionResult Student()
  {
    return View();
  }

  [HttpGet]
  public IActionResult CheckStudentProgress()
  {
    string authToken = Request.Cookies["AuthToken"];
    bool result = _studentService.CheckIfUserPerformInititalLogin(authToken);

    return Json(new { initialLogin = result });
  }

  [HttpGet]
  public IActionResult GetPersonalDetails(bool initialLogin)
  {
    string email = Request.Cookies["Email"];
    var userDetails = _studentService.GetUserDetails(email, initialLogin);
    return PartialView("_PersonalDetailsStudent", userDetails);
  }

  [HttpGet]
  public IActionResult GetAcademicDetails()
  {
    string email = Request.Cookies["Email"];
    var studentDetails = _studentService.GetStudentDetails(email);
    return PartialView("_AcademicDetailsStudent", studentDetails);
  }

  [HttpGet]
  public IActionResult ResumeUploadView()
  {
    return PartialView("_ResumeUpload");
  }

  [HttpGet]
  public IActionResult GetResumeInfo()
  {
    var resumeInfo = _resumeService.GetResumeForStudent();
    return Json(new { data = resumeInfo });
  }

  [HttpGet]
  public IActionResult GetDepartmentForStudent()
  {
    string email = Request.Cookies["Email"];
    var studentDetails = _studentService.GetStudentDetails(email);
    return Json(new { departmentId = studentDetails.DepartmentId });
  }

  [HttpGet]
  public IActionResult GetStudentData()
  {
    string email = Request.Cookies["Email"];
    var studentDetails = _studentService.GetCompleteStudentDetails(email);
    return PartialView("StudentDetails", studentDetails);
  }

  [HttpGet]
  public IActionResult UpdateStudentData()
  {
    return PartialView("UpdateStudentDetails");
  }

  [HttpGet]
  public IActionResult AcademicDetails()
  {
    return PartialView("_AcademicDetailsStudent");
  }

  [HttpGet]
  public IActionResult UpdateStudentDetails()
  {
    return PartialView("RegisterStudent");
  }

  [HttpPost]
  public IActionResult AddPersonalDetails(UserDetailsDTO userDetails)
  {
    var result = _studentService.AddPersonalDetails(userDetails);

    return Json(new { success = result.Success, message = result.Message });
  }

  [HttpGet]
  public IActionResult GetDepartments()
  {
    var departments = _studentService.GetDepartments();

    return Json(new { departments = departments });
  }

  [HttpPost]
  public IActionResult UpdateAcademicDetails(StudentAcademicDetailsDTO studentDetails)
  {
    string email = Request.Cookies["Email"];

    var result = _studentService.UpdateAcademicDetails(studentDetails, email);

    return Json(new { success = result.Success, message = result.Message });
  }

  [HttpPost]
  public async Task<IActionResult> UploadResume(ResumeUploadDTO resumeUpload)
  {
    try
    {
      var result = await _studentService.AddResume(resumeUpload);

      return Json(new ApiResponseDTO<string>(result.Success, result.Message));
    }
    catch (Exception Ex)
    {
      return Json(new ApiResponseDTO<string>(false, "Error In Updating Resume"));
    }
  }


}
