using Microsoft.AspNetCore.Mvc;
using PlacementPortal.BLL.IService;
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


  // [HttpGet("PersonalDetails")]
  public IActionResult PersonalDetails()
  {
    string email = Request.Cookies["Email"];
    var userDetails = _studentService.GetUserDetails(email);
    return PartialView("_PersonalDetailsStudent", userDetails);
  }

  public IActionResult GetStudentData(){
    return PartialView("StudentDetails");
  }

  public IActionResult UpdateStudentData(){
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
  public IActionResult AddPersonalDetails(UserDetailsDTO userDetails){
    var result = _studentService.AddPersonalDetails(userDetails);
    
      return Json(new {success = result.Success , message = result.Message});

  }
}
