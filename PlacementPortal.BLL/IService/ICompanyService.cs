using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface ICompanyService
{
 
  Task<PaginationDTO<CompanyProfileDTO>> GetCompanyProfilesPaginated(PaginationRequestDTO paginationRequest, JobFiltersDTO jobFilters);

  Task<GenericReturnDTO> AddCompanyProfile(CompanyProfileDTO companyProfile);

  Task<OperationStatusViewModel> UpdateCompanyProfile(CompanyProfileDTO companyProfile, int companyId);

  Task<OperationStatusViewModel> UpdateJobListings(JobListingOperationDTO jobListingData);

  Task<CompanyProfileDTO> GetCompanyDetailById(int companyId);

  Task<OperationStatusViewModel> DeleteCompanyProfile(int companyId);

  Task<PaginationDTO<CompanyJobListingDTO>> GetCompanyJobListingsPaginated(int companyId, PaginationRequestDTO paginationRequest, JobFiltersDTO jobFilters);

  Task<List<CompanyJobListingDTO>> GetCompanyJobListings(string companyId);

  Task<List<CompanyProfile>> GetJobsClosingWithin24HoursAsync();

  string ProtectId(int id);

  int UnProtectId(string id);

  
}
