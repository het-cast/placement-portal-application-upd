using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IAuthenticateService
{
    AuthenticationResultViewModel AuthenticateUser(UserCredentialsDTO userCredentials);

    OperationStatusViewModel ResetPassword(PasswordResetDTO passwordReset);

    bool CheckUserExistsByEmail(string email);

    OperationStatusViewModel AddStudentCredentials(AddRegisterStudentDTO addRegisterStudent);
}
