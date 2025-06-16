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

  public StudentController(IStudentService studentService)
  {
    _studentService = studentService;
  }

  [CustomAuthorize(new string[] { "Student", "TPO" }, "/Student/Student", "/Company/Company")]
  public IActionResult Student()
  {
    return View();
  }

  public IActionResult CheckStudentProgress()
  {
    string authToken = Request.Cookies["AuthToken"];
    bool result = _studentService.CheckIfUserPerformInititalLogin(authToken);

    return Json(new { initialLogin = result });
  }

  public IActionResult GetPersonalDetails()
  {
    string email = Request.Cookies["Email"];
    var userDetails = _studentService.GetUserDetails(email, "Update");
    return PartialView("_PersonalDetailsStudent", userDetails);
  }

  public IActionResult GetAcademicDetails()
  {
    string email = Request.Cookies["Email"];
    var studentDetails = _studentService.GetStudentDetails(email);
    return PartialView("_AcademicDetailsStudent", studentDetails);
  }

  public IActionResult GetDepartmentForStudent()
  {
    string email = Request.Cookies["Email"];
    var studentDetails = _studentService.GetStudentDetails(email);
    return Json(new { departmentId = studentDetails.DepartmentId });
  }


  // [HttpGet("PersonalDetails")]
  public IActionResult PersonalDetails()
  {
    string email = Request.Cookies["Email"];
    var userDetails = _studentService.GetUserDetails(email, "Register");
    return PartialView("_PersonalDetailsStudent", userDetails);
  }

  public IActionResult GetStudentData()
  {
    string email = Request.Cookies["Email"];
    var studentDetails = _studentService.GetCompleteStudentDetails(email);
    return PartialView("StudentDetails", studentDetails);
  }

  public IActionResult UpdateStudentData()
  {
    return PartialView("UpdateStudentDetails");
  }


  // [HttpGet("AcademicDetails")]
  public IActionResult AcademicDetails()
  {
    // return View();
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
      if (resumeUpload.ResumeFile != null)
      {
        var (resumePath, originalFileName) = await FileHelper.SaveResumeAsync(resumeUpload.ResumeFile);
        resumeUpload.ResumePath = resumePath;
        resumeUpload.OriginalFileName = originalFileName;
        var result = _studentService.AddResume(resumeUpload);
      }

      return RedirectToAction("Student", "Student");
    }
    catch (Exception Ex)
    {
      return RedirectToAction("Company", "Company");
    }
  }


}
