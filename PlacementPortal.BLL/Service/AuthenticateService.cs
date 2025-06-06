using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Service;

public class AuthenticateService : IAuthenticateService
{
    // private readonly IAuthenticationRepository _authenticationRepository;

    private readonly IUnitOfWork _unitOfWork;

    public AuthenticateService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // public AuthenticateService(IAuthenticationRepository authenticationRepository)
    // {
    //     _authenticationRepository = authenticationRepository;
    // }


    public OperationStatusViewModel AuthenticateUser(UserCredentialsDTO userCredentials)
    {
        OperationStatusViewModel result = new();
        try
        {
            var user = _unitOfWork.AuthenticationRepository.GetFirstOrDefault(u => userCredentials.Email.ToLower().Trim().Equals(u.Email.ToLower().Trim()));

            if (user == null  || user.Password != userCredentials.Password)
            {
                result.Success = false;
                result.Message = "Invalid Credentials";
                return result;
            }

            result.Success = true;
            result.Message = "User Authenticated";

        }
        catch (Exception Ex)
        {
            result.Success = false;
            result.Message = "Some error occurred in log in";
        }
        return result;
    }

}
