using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IJobApplicationService
{
    OperationStatusViewModel SubmitJobApplicationAsync(int jobListingId);

    PaginationDTO<StudentJobApplicationDTO> GetPersonalApplicationsPaginated(PaginationRequestDTO paginationRequest);

    PaginationDTO<StudentJobApplicationDTO> GetApplicationsForTpoPaginated(PaginationRequestDTO paginationRequest);

    JobApplicationDataDTO GetApplicationDetails(int applicationId);
}
