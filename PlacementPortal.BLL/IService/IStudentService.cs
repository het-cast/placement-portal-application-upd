using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IStudentService
{
    bool CheckIfUserPerformInititalLogin(string token);

    UserDetailsDTO GetUserDetails(string email);

    OperationStatusViewModel AddPersonalDetails(UserDetailsDTO userDetailsDTO);
}
