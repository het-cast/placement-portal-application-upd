using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface ICompanyService
{
  GenericReturnDTO AddCompanyProfile(CompanyProfileDTO companyProfile);
}
