using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface ICompanyService
{

  PaginationDTO<CompanyProfileDTO> GetCompanyProfilesPaginated(int currentPage, int pageSize, string searchFilter, string sortColumn, string sortOrder);

  GenericReturnDTO AddCompanyProfile(CompanyProfileDTO companyProfile);

  OperationStatusViewModel AddJobListings(List<CompanyJobListingDTO> jobListings);

  CompanyProfileDTO GetCompanyDetailById(int companyId);

  PaginationDTO<CompanyJobListingDTO> GetCompanyJobListingsPaginated(int companyId, int currentPage, int pageSize, string searchFilter, string sortColumn, string sortOrder);
}
