using Microsoft.AspNetCore.Mvc;
using PlacementPortal.BLL.Enums;
using PlacementPortal.BLL.IService;
using PlacementPortal.BLL.Service;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.Web.Controllers;

public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;

    private readonly IResumeService _resumeService;

    private readonly IJWTService _jWTService;

    public DashboardController(IDashboardService dashboardService, IJWTService jWTService, IResumeService resumeService)
    {
        _dashboardService = dashboardService;
        _jWTService = jWTService;
        _resumeService = resumeService;

    }


    public IActionResult Dashboard()
    {
        try
        {
            return View();
        }
        catch (Exception Ex)
        {
            return RedirectToAction("Login", "Authentication");
        }


    }

    public IActionResult GetDashboardDetails(string dateSelect)
    {
        try
        {
            var tokenDetails = _jWTService.GetTokenData();
            if (tokenDetails.Role == RoleEnum.TPO.ToString())
            {
                return GetTPODashboardDetails(dateSelect);
            }
            else if (tokenDetails.Role == RoleEnum.Student.ToString())
            {
                return GetStudentDashboardDetails(dateSelect);
            }
            return RedirectToAction("Login", "Authentication");
        }
        catch (Exception Ex)
        {
            return RedirectToAction("Dashboard");
        }
    }

    public IActionResult GetTPODashboardDetails(string dateSelect)
    {
        try
        {
            var dashboardDetails = _dashboardService.GetTPODashboardDetails(dateSelect);
            return PartialView("_TPODashboard", dashboardDetails);
        }
        catch (Exception Ex)
        {
            return Json(new { success = false, message = "Failed to Load Dashboard Details" });
        }


    }

    public IActionResult GetStudentDashboardDetails(string dateSelect)
    {
        try
        {
            var dashboardDetails = _dashboardService.GetStudentDashboardDetails(dateSelect);
            return PartialView("_StudentDashboard", dashboardDetails);
        }
        catch(Exception Ex){
            return Json(new { success = false, message = "Failed to Load Dashboard Details" });
        }
    }

}
