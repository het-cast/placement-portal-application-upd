using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.ViewModels;
using BcryptHash = BCrypt.Net.BCrypt;

namespace PlacementPortal.BLL.Service;

public class AuthenticateService : IAuthenticateService
{
    // private readonly IAuthenticationRepository _authenticationRepository;

    private readonly IUnitOfWork _unitOfWork;

    private readonly IJWTService _jWTService;

    public AuthenticateService(IUnitOfWork unitOfWork, IJWTService jWTService)
    {
        _unitOfWork = unitOfWork;
        _jWTService = jWTService;

    }

    // public AuthenticateService(IAuthenticationRepository authenticationRepository)
    // {
    //     _authenticationRepository = authenticationRepository;
    // }


    public AuthenticationResultViewModel AuthenticateUser(UserCredentialsDTO userCredentials)
    {
        AuthenticationResultViewModel result = new() { Message = string.Empty, Token = string.Empty, Role = string.Empty, Email = string.Empty };
        try
        {
            var user = _unitOfWork.AuthenticationRepository.GetFirstOrDefault(u => userCredentials.Email.ToLower().Trim().Equals(u.Email.ToLower().Trim()));

            if (user == null  || !BcryptHash.Verify(userCredentials.Password, user.Password))
            {
                result.Success = false;
                result.Message = "Invalid Credentials";
                // result.Token = '';
                return result;
            }

            int roleId = 2;

            var role = user.RoleId switch
            {
                1 => "Admin",
                2 => "TPO",
                3 => "Student",
                _ => "Unknown"
            };

            var token = _jWTService.GenerateJwtToken(user.Email, role, 1440);

            if(string.IsNullOrEmpty(token)){
                result.Success = false;
                result.Message = "Error in JWT Token generation";
                return result;
            }

            result.Success = true;
            result.Message = "User Authenticated";
            result.Token = token;
            result.Role = role;
            result.Email = user.Email;

        }
        catch (Exception Ex)
        {
            result.Success = false;
            result.Message = "Some error occurred in log in";
        }
        return result;
    }

}
