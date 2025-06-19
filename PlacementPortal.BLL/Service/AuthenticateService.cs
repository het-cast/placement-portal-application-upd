using PlacementPortal.BLL.Enums;
using PlacementPortal.BLL.Helper;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;
using BcryptHash = BCrypt.Net.BCrypt;

namespace PlacementPortal.BLL.Service;

public class AuthenticateService : IAuthenticateService
{
    private readonly IUnitOfWork _unitOfWork;

    private readonly IJWTService _jWTService;

    private readonly EmailHelper emailHelper;

    public AuthenticateService(IUnitOfWork unitOfWork, IJWTService jWTService, EmailHelper emailHelper)
    {
        _unitOfWork = unitOfWork;
        _jWTService = jWTService;
        this.emailHelper = emailHelper;
    }

    public async Task<AuthenticationResultViewModel> AuthenticateUser(UserCredentialsDTO userCredentials)
    {
        AuthenticationResultViewModel result = new() { Message = string.Empty, Token = string.Empty, Role = string.Empty, Email = string.Empty };
        try
        {

            UserAccount? user = await _unitOfWork.AuthenticationRepository
                                                 .GetFirstOrDefault(u => u.Email.Equals(userCredentials.Email.ToLower().Trim()));

            if (user == null)
            {
                result.Success = false;
                result.Message = "Invalid Credentials";
                return result;
            }

            if (!BcryptHash.Verify(userCredentials.Password, user.Password))
            {
                result.Success = false;
                result.Message = "Invalid Credentials";
                return result;
            }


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
        catch (Exception)
        {
            result.Success = false;
            result.Message = "Some error occurred in log in";
        }
        return result;
    }

    public async Task<OperationStatusViewModel> ResetPassword(PasswordResetDTO passwordReset)
    {

        OperationStatusViewModel result = new() { Success = false };

        UserAccount? userAccount = await _unitOfWork.AuthenticationRepository
                                     .GetFirstOrDefault(ua => ua.Email.ToLower().Trim() == passwordReset.Email.ToLower().Trim())!;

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
        await _unitOfWork.SaveChangesAsync();

        if (!status.Success)
        {
            result.Message = "Password not changed successfully";
            return result;
        }

        result.Success = true;
        result.Message = "Password changed successfully";

        return result;
    }

    public async Task<bool> CheckUserExistsByEmail(string email)
    {
        string emailToBeSearched = email.Trim().ToLower();
        UserAccount? existingUser = await _unitOfWork.AuthenticationRepository.GetFirstOrDefault(ua => ua.Email == emailToBeSearched)!;

        if (existingUser != null)
        {
            return true;
        }

        return false;

    }

    public async Task<OperationStatusViewModel> AddStudentCredentials(AddRegisterStudentDTO addRegisterStudent)
    {
        OperationStatusViewModel result = new();
        string formattedEmail = addRegisterStudent.Email!.ToLower().Trim();
        UserAccount? existingStudent = await _unitOfWork.AuthenticationRepository.GetFirstOrDefault(u => u.Email == formattedEmail)!;

        if (existingStudent != null)
        {
            result.Message = "Student already exists";
            return result;
        }

        UserAccount newStudent = new UserAccount
        {
            Email = formattedEmail,
            Password = BcryptHash.HashPassword(addRegisterStudent.Password),
            RoleId = (int)RoleEnum.Student
        };

        GenericReturnDTO addStudentResult = await _unitOfWork.AuthenticationRepository.Add(newStudent);
        await _unitOfWork.SaveChangesAsync();

        result.Success = true;
        result.Message = "Student added successfully";

        string htmlMessage = @$"
                            <div style='background-color: #0066a7; height: 100px; display: flex;justify-content:center; gap-2; align-items:center ' class=''>
                                <img style='height: 80px;'  alt=''>
                                <h2 style='color:white;'>PLacement Portal Application</h2>
                            </div>
                            <div>

                            <div>
                              <p>Welcome to Placement Portal - :) </p>
                            </div>
                            <div class='m-3'>
                              <h4>Login Details : </h4>
                            </div>
                            <div class='m-3 d-flex flex-column'>
                                <span >Username : {formattedEmail}</span>
                                <span> Password : {addRegisterStudent.Password}</span>
                            </div
                            </div>";
        await emailHelper.SendEmailAsync(formattedEmail, "Student Added to system", htmlMessage);
        
        return result;
    }
}
