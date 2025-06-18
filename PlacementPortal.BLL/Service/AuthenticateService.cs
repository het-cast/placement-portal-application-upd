using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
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

    public AuthenticationResultViewModel AuthenticateUser(UserCredentialsDTO userCredentials)
    {
        AuthenticationResultViewModel result = new() { Message = string.Empty, Token = string.Empty, Role = string.Empty, Email = string.Empty };
        try
        {
            UserAccount? user = _unitOfWork.AuthenticationRepository.GetFirstOrDefault(u => userCredentials.Email.ToLower().Trim().Equals(u.Email.ToLower().Trim()));

            if (user == null || !BcryptHash.Verify(userCredentials.Password, user.Password))
            {
                result.Success = false;
                result.Message = "Invalid Credentials";
                return result;
            }

            int roleId = 2;

            string role = user.RoleId switch
            {
                1 => "Admin",
                2 => "TPO",
                3 => "Student",
                _ => "Unknown"
            };

            string token = _jWTService.GenerateJwtToken(user.Email, role, 1440);

            if (string.IsNullOrEmpty(token))
            {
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

    public OperationStatusViewModel ResetPassword(PasswordResetDTO passwordReset)
    {

        OperationStatusViewModel result = new() { Success = false };

        UserAccount? userAccount = _unitOfWork.AuthenticationRepository
                                     .GetFirstOrDefault(ua => ua.Email.ToLower().Trim() == passwordReset.Email.ToLower().Trim());

        if (userAccount == null)
        {
            result.Message = "User does not exist with this email";
            return result;
        }

        if (!passwordReset.PasswordReset.Equals(passwordReset.PasswordResetConfirm))
        {
            result.Message = "Passwords do not match";
            return result;
        }

        userAccount.Password = BcryptHash.HashPassword(passwordReset.PasswordResetConfirm);

        GenericReturnDTO status = _unitOfWork.AuthenticationRepository.Update(userAccount);

        if (!status.Success)
        {
            result.Message = "Password not changed successfully";
            return result;
        }

        result.Success = true;
        result.Message = "Password changed successfully";

        return result;
    }

    public bool CheckUserExistsByEmail(string email){
        string emailToBeSearched = email.Trim().ToLower();
        UserAccount? existingUser = _unitOfWork.AuthenticationRepository.GetFirstOrDefault(ua => ua.Email == emailToBeSearched);

        if(existingUser != null){
            return true;
        }

        return false;

    }

    public OperationStatusViewModel AddStudentCredentials(AddRegisterStudentDTO addRegisterStudent){
        OperationStatusViewModel result = new();
        string formattedEmail = addRegisterStudent.Email!.ToLower().Trim();
        UserAccount? existingStudent = _unitOfWork.AuthenticationRepository.GetFirstOrDefault(u => u.Email == formattedEmail);

        if(existingStudent == null){
            result.Message = "Student already exists";
            return result;
        }

        UserAccount newStudent = new UserAccount{
            Email = formattedEmail,
            Password = BcryptHash.HashPassword(addRegisterStudent.Password)
        };

        GenericReturnDTO addStudentResult = _unitOfWork.AuthenticationRepository.Add(newStudent);

        result.Success = true;
        result.Message = "Student added successfully";
        return result;

    }

}
