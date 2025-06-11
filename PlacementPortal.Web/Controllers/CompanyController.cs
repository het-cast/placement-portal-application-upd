using Microsoft.AspNetCore.Mvc;
using PlacementPortal.BLL.IService;

namespace PlacementPortal.Web.Controllers;

public class CompanyController : Controller
{
  private readonly ICompanyService _companyService;
    public CompanyController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public IActionResult GetCompaniesList(){
      var CompanyProfiles = _companyService.GetCompanyProfilesPaginated(1, 5, "", "", "asc");
      // return Json(new {message = "Company list is now here brother", companies = CompanyProfiles});
      return PartialView("~/Views/TPO/_CompaniesList.cshtml", CompanyProfiles);
    }

    [HttpGet]
    public IActionResult GetJobListingsByCompany(int companyId){
      try{

      var companyJobListings = _companyService.GetCompanyJobListingsPaginated(1, 1, 5, "", "", "asc");
      return PartialView("_CompanyJobListings", companyJobListings);
      }
      catch(Exception Ex){
        throw new Exception();
      }
      // return Json(new { jobListings = companyJobListings});
    }
}
