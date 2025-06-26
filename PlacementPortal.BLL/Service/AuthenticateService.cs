using System.Web;
using PlacementPortal.BLL.Constants;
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

    public async Task<AuthenticationResultDTO> AuthenticateUser(UserCredentialsViewModel userCredentials)
    {
        AuthenticationResultDTO result = new();
        try
        {

            UserAccount? user = await _unitOfWork.AuthenticationRepository
                                                 .GetFirstOrDefault(u => u.Email.Equals(userCredentials.Email.ToLower().Trim()))!;

            if (user == null || !BcryptHash.Verify(userCredentials.Password, user.Password))
            {
                result.Success = false;
                result.Message = Consts.AuthenticationConst.InvalidCredentials;
                return result;
            }

            string role = (RoleEnum)user.RoleId switch
            {
                RoleEnum.Admin => RoleEnum.Admin.ToString(),
                RoleEnum.TPO => RoleEnum.TPO.ToString(),
                RoleEnum.Student => RoleEnum.Student.ToString(),
                _ => RoleConsts.Unknown
            };

            string token = _jWTService.GenerateJwtToken(user.Id, user.Email, role, 1440);

            if (string.IsNullOrEmpty(token))
            {
                result.Success = false;
                result.Message = Consts.AuthenticationConst.jwtTokenGenerationError;
                return result;
            }

            result.Success = true;
            result.Message = Consts.AuthenticationConst.AuthenticationSuccessfull;
            result.Token = token;
            result.Role = role;
            result.Email = user.Email;
            result.UserId = user.Id;

        }
        catch (Exception)
        {
            result.Success = false;
            result.Message = Consts.AuthenticationConst.AuthenticationFailed;
        }
        return result;
    }

    public async Task<OperationStatusDTO> ResetPassword(PasswordResetDTO passwordReset)
    {

        OperationStatusDTO result = new() { Success = false };

        UserAccount? userAccount = await _unitOfWork.AuthenticationRepository
                                                    .GetFirstOrDefault(ua => ua.Email.ToLower().Trim() == passwordReset.Email.ToLower().Trim())!;

        if (userAccount == null)
        {
            result.Message = Consts.UserConst.UserNotFound;
            return result;
        }

        if (!passwordReset.PasswordReset.Equals(passwordReset.PasswordResetConfirm))
        {
            result.Message = Consts.AuthenticationConst.PasswordsNotMatching;
            return result;
        }

        userAccount.Password = BcryptHash.HashPassword(passwordReset.PasswordResetConfirm);

        GenericReturnDTO status = _unitOfWork.AuthenticationRepository.Update(userAccount);
        await _unitOfWork.SaveChangesAsync();

        if (!status.Success)
        {
            result.Message = Consts.AuthenticationConst.PasswordChangeFailed;
            return result;
        }

        result.Success = true;
        result.Message = Consts.AuthenticationConst.PasswordChangeSuccessfully;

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

    public async Task<OperationStatusDTO> ForgotPasswordPost(string email, string resetUrl)
    {
        OperationStatusDTO result = new();
        bool userExists = await CheckUserExistsByEmail(email);

        if (!userExists)
        {
            result.Message = GeneralConst.UserNotFound;
            return result;
        }

        string htmlMessage = EmailConsts.GenerateResetUrlHtml(resetUrl);
        bool emailSent = await emailHelper.SendEmailAsync(email, EmailConsts.PasswordRequestSubject, htmlMessage);

        if (emailSent)
        {
            result.Message = Consts.GeneralConst.MailSuccess;
            return result;
        }

        result.Message = Consts.GeneralConst.MailFailed;
        return result;
    }

    public async Task<OperationStatusDTO> AddStudentCredentials(AddRegisterStudentViewModel addRegisterStudent)
    {
        OperationStatusDTO result = new();
        string formattedEmail = addRegisterStudent.Email!.ToLower().Trim();
        UserAccount? existingStudent = await _unitOfWork.AuthenticationRepository.GetFirstOrDefault(u => u.Email == formattedEmail)!;

        if (existingStudent != null)
        {
            result.Message = Consts.UserConst.UserAlreadyExists;
            return result;
        }

        UserAccount newStudent = new()
        {
            Email = formattedEmail,
            Password = BcryptHash.HashPassword(addRegisterStudent.Password),
            RoleId = (int)RoleEnum.Student
        };

        GenericReturnDTO addStudentResult = await _unitOfWork.AuthenticationRepository.Add(newStudent);
        await _unitOfWork.SaveChangesAsync();

        result.Success = true;
        result.Message = Consts.UserConst.UserAddSuccess;

        string htmlMessage = EmailConsts.GenerateAddUserHtml(formattedEmail, addRegisterStudent.Password ?? "");
        await emailHelper.SendEmailAsync(formattedEmail, EmailConsts.StudentAddEmailSubject, htmlMessage);

        return result;
    }

    public async Task<OperationStatusDTO> AddUserCredentials(AddRegisterUserViewModel addUser)
    {
        OperationStatusDTO result = new();
        string formattedEmail = addUser.Email!.ToLower().Trim();
        UserAccount? existingUser = await _unitOfWork.AuthenticationRepository.GetFirstOrDefault(u => u.Email == formattedEmail)!;

        if (existingUser != null)
        {
            result.Message = Consts.UserConst.UserAlreadyExists;
            return result;
        }

        UserAccount newUser = new()
        {
            Email = formattedEmail,
            Password = BcryptHash.HashPassword(addUser.Password),
            RoleId = addUser.RoleId ?? (int)RoleEnum.TPO
        };

        GenericReturnDTO addStudentResult = await _unitOfWork.AuthenticationRepository.Add(newUser);
        await _unitOfWork.SaveChangesAsync();

        result.Success = true;
        result.Message = Consts.UserConst.UserAddSuccess;

        string htmlMessage = EmailConsts.GenerateAddUserHtml(formattedEmail, newUser.Password ?? "");
        await emailHelper.SendEmailAsync(formattedEmail, EmailConsts.GenerateAddedUserSubject(((RoleEnum)addUser.RoleId!).ToString()!), htmlMessage);

        return result;
    }
}
