using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface ICompanyService
{

  Task<PaginationDTO<CompanyProfileDTO>> GetCompanyProfilesPaginated(int currentPage, int pageSize, string searchFilter, string sortColumn, string sortOrder, JobFiltersDTO jobFilters);

  Task<GenericReturnDTO> AddCompanyProfile(CompanyProfileDTO companyProfile);

  Task<OperationStatusViewModel> UpdateCompanyProfile(CompanyProfileDTO companyProfile, int companyId);

  Task<OperationStatusViewModel> AddJobListings(List<CompanyJobListingDTO> jobListings);

  Task<OperationStatusViewModel> UpdateJobListings(List<CompanyJobListingDTO> jobListings);

  Task<CompanyProfileDTO> GetCompanyDetailById(int companyId);

  Task<PaginationDTO<CompanyJobListingDTO>> GetCompanyJobListingsPaginated(int companyId, int currentPage, int pageSize, string searchFilter, string sortColumn, string sortOrder, JobFiltersDTO jobFilters);

  Task<List<CompanyJobListingDTO>> GetCompanyJobListings(int companyId);

  
}
