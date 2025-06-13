using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface ICompanyService
{

  PaginationDTO<CompanyProfileDTO> GetCompanyProfilesPaginated(int currentPage, int pageSize, string searchFilter, string sortColumn, string sortOrder, JobFiltersDTO jobFilters);

  GenericReturnDTO AddCompanyProfile(CompanyProfileDTO companyProfile);

  OperationStatusViewModel UpdateCompanyProfile(CompanyProfileDTO companyProfile, int companyId);

  OperationStatusViewModel AddJobListings(List<CompanyJobListingDTO> jobListings);

  OperationStatusViewModel UpdateJobListings(List<CompanyJobListingDTO> jobListings);

  CompanyProfileDTO GetCompanyDetailById(int companyId);

  PaginationDTO<CompanyJobListingDTO> GetCompanyJobListingsPaginated(int companyId, int currentPage, int pageSize, string searchFilter, string sortColumn, string sortOrder, JobFiltersDTO jobFilters);

  List<CompanyJobListingDTO> GetCompanyJobListings(int companyId);

  
}
