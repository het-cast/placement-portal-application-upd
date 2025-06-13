using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IJobApplicationService
{
    OperationStatusViewModel SubmitJobApplicationAsync(int jobListingId);
}
