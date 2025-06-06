using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IAuthenticateService
{
    OperationStatusViewModel AuthenticateUser(UserCredentialsDTO userCredentials);
}
