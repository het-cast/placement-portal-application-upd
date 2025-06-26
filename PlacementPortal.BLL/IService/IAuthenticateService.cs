using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IAuthenticateService
{
    Task<AuthenticationResultDTO> AuthenticateUser(UserCredentialsViewModel userCredentials);

    Task<OperationStatusDTO> ResetPassword(PasswordResetDTO passwordReset);

    Task<bool> CheckUserExistsByEmail(string email);

    Task<OperationStatusDTO> AddStudentCredentials(AddRegisterStudentViewModel addRegisterStudent);

    Task<OperationStatusDTO> AddUserCredentials(AddRegisterUserViewModel addUser);

    Task<OperationStatusDTO> ForgotPasswordPost(string email, string resetUrl);
}
