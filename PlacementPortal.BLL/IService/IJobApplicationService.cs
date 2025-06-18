using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IJobApplicationService
{
    Task<OperationStatusViewModel> SubmitJobApplicationAsync(int jobListingId);

    Task<PaginationDTO<StudentJobApplicationDTO>> GetPersonalApplicationsPaginated(PaginationRequestDTO paginationRequest);

    Task<PaginationDTO<StudentJobApplicationDTO>> GetApplicationsForTpoPaginated(PaginationRequestDTO paginationRequest);

    Task<JobApplicationDataDTO> GetApplicationDetails(int applicationId);
}
