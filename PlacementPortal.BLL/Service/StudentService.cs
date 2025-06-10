using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Service;

public class StudentService : IStudentService
{
    private IUnitOfWork _unitOfWork;

    private IJWTService _jWTService;

    public StudentService(IUnitOfWork unitOfWork, IJWTService jWTService)
    {
        _unitOfWork = unitOfWork;
        _jWTService = jWTService;

    }

    public bool CheckIfUserPerformInititalLogin(string token){
        var claimDetails = _jWTService.ValidateToken(token);

        string emailOfUserLoggedIn = claimDetails.Item1;

        var LoggedInUser = _unitOfWork.AuthenticationRepository.GetFirstOrDefault(u => u.Email.ToLower().Trim() == emailOfUserLoggedIn.ToLower().Trim());

        if(LoggedInUser!= null && LoggedInUser.IsInitialLogin == true){
            return true;
        }

        return false;
    }

    public UserDetailsDTO GetUserDetails(string email){
        var studentPersonalDetails = _unitOfWork.UserDetailsRepository.GetFirstOrDefault(ud => ud.User.Email.ToLower().Trim() == email.ToLower().Trim());
        UserDetailsDTO userDetails = new UserDetailsDTO{
            FirstName = studentPersonalDetails.FirstName,
            MiddleName = studentPersonalDetails.MiddleName,
            LastName = studentPersonalDetails.LastName,
            // Phone = (long)(studentPersonalDetails.Phone ?? null),
            Email = email.ToLower().Trim(),
            // Address = studentPersonalDetails.Address ?? 
        };

        return userDetails;
    }

    public OperationStatusViewModel AddPersonalDetails(UserDetailsDTO userDetailsDTO){
        OperationStatusViewModel result = new()
        {
            Success = false,
            Message = "User Details not added"
        };  

        var existingUser = _unitOfWork.UserDetailsRepository.GetFirstOrDefault(ud => ud.User.Email.ToLower().Trim() == userDetailsDTO.Email.ToLower().Trim());

        // UserDetail userDetail = new()
        // {
           existingUser.Id = existingUser.Id;
           existingUser.CityId = 4;
           existingUser.StateId = 1;
           existingUser.Address = userDetailsDTO.Address;
           existingUser.Phone = userDetailsDTO.Phone;
           existingUser.FirstName = userDetailsDTO.FirstName;
           existingUser.MiddleName = userDetailsDTO.MiddleName;
           existingUser.LastName = userDetailsDTO.LastName;
        // };

        GenericReturnDTO status = _unitOfWork.UserDetailsRepository.Update(existingUser);

        if(!status.Success){
            result.Success = false;
            result.Message = "User Details not added Successfully";
            return result;
        }

        result.Success = true;
        result.Message = "User Details added";
        return result;   
    }
}
