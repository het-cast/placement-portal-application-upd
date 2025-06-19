using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IGlobalService
{
    TokenDataDTO GetTokenData();

    Task<bool> IsStudentRegistrationComplete();

    Task<bool> IsEverythingSubmittedByStudent();
}
