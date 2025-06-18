using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IStudentService
{
    Task<bool> CheckIfUserPerformInititalLogin(string token);

    Task<UserDetailsDTO> GetUserDetails(string email, bool IsInitialLogin);

    Task<OperationStatusViewModel> AddPersonalDetails(UserDetailsDTO userDetailsDTO);

    Task<List<DepartmentDTO>> GetDepartments();

    Task<OperationStatusViewModel> UpdateAcademicDetails(StudentAcademicDetailsDTO dto, string email);

    Task<StudentAcademicDetailsDTO> GetStudentDetails(string email);

    Task<ResumeDataDTO> GetResumeDetails(string email);

    Task<StudentViewModel> GetCompleteStudentDetails(string email);

    Task<OperationStatusViewModel> AddResume(ResumeUploadDTO resumeUpload);
}
