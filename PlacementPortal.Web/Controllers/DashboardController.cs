using Microsoft.AspNetCore.Mvc;
using PlacementPortal.BLL.Constants;
using PlacementPortal.BLL.Enums;
using PlacementPortal.BLL.IService;
using PlacementPortal.BLL.Service;
using PlacementPortal.BLL.Services;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.Web.Controllers;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;

    private readonly IGlobalService _globalService;

    public DashboardController(IDashboardService dashboardService, IGlobalService globalService)
    {
        _dashboardService = dashboardService;
        _globalService = globalService;
    }

    [CustomAuthorize(new string[] { "Student", "TPO" })]
    [HttpGet]
    public IActionResult Dashboard()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboardDetails(string dateSelect)
    {
        try
        {
            var tokenDetails = _globalService.GetTokenData();
            if (tokenDetails.Role == RoleEnum.TPO.ToString())
            {
                return await GetTPODashboardDetails(dateSelect);
            }
            else if (tokenDetails.Role == RoleEnum.Student.ToString())
            {
                return await GetStudentDashboardDetails(dateSelect);
            }
            return RedirectToAction("Login", "Authentication");
        }
        catch (Exception)
        {
            return RedirectToAction("Dashboard");
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetTPODashboardDetails(string dateSelect)
    {
        try
        {
            var dashboardDetails = await _dashboardService.GetTPODashboardDetails(dateSelect);
            return PartialView("_TPODashboard", dashboardDetails);
        }
        catch (Exception)
        {
            return Json(ApiResponse.Fail<string>(Consts.DashboardConst.FetchingFailed));
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetStudentDashboardDetails(string dateSelect)
    {
        try
        {
            var dashboardDetails = await _dashboardService.GetStudentDashboardDetails(dateSelect);
            return PartialView("_StudentDashboard", dashboardDetails);
        }
        catch (Exception)
        {
            return Json(ApiResponse.Fail<string>(Consts.DashboardConst.FetchingFailed));
        }
    }
}
