using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IGlobalService
{
    TokenDataDTO GetTokenData();

    bool IsStudentRegistrationComplete();
}
