using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IJobApplicationService
{
    Task<OperationStatusViewModel> SubmitJobApplicationAsync(int jobListingId);

    Task<PaginationDTO<StudentJobApplicationDTO>> GetPersonalApplicationsPaginated(PaginationRequestDTO paginationRequest);

    Task<PaginationDTO<StudentJobApplicationDTO>> GetApplicationsForTpoPaginated(PaginationRequestDTO paginationRequest, int statusFilter);

    Task<JobApplicationDataDTO> GetApplicationDetails(int applicationId);

    Task<PaginationDTO<StudentJobApplicationDTO>> GetPersonalApplicationsPaginatedEnhanced(PaginationRequestDTO paginationRequest);

    Task<OperationStatusViewModel> UpdateApplicationStatus(int applicationId, int applyStatus);
}
