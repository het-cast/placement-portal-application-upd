using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IAuthenticateService
{
    Task<AuthenticationResultViewModel> AuthenticateUser(UserCredentialsDTO userCredentials);

    Task<OperationStatusViewModel> ResetPassword(PasswordResetDTO passwordReset);

    Task<bool> CheckUserExistsByEmail(string email);

    Task<OperationStatusViewModel> AddStudentCredentials(AddRegisterStudentDTO addRegisterStudent);

    Task<OperationStatusViewModel> ForgotPasswordPost(string email, string resetUrl);
}
