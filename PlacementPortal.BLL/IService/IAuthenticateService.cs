using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IAuthenticateService
{
    AuthenticationResultViewModel AuthenticateUser(UserCredentialsDTO userCredentials);
}
