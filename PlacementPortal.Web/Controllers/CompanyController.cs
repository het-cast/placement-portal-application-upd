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

    

}
