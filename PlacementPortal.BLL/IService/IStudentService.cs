using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IStudentService
{
    bool CheckIfUserPerformInititalLogin(string token);

    UserDetailsDTO GetUserDetails(string email, string retrievalForm);

    OperationStatusViewModel AddPersonalDetails(UserDetailsDTO userDetailsDTO);

    List<DepartmentDTO> GetDepartments();

    OperationStatusViewModel UpdateAcademicDetails(StudentAcademicDetailsDTO dto, string email);

    StudentAcademicDetailsDTO GetStudentDetails(string email);

    StudentViewModel GetCompleteStudentDetails(string email);

    OperationStatusViewModel AddResume(ResumeUploadDTO resumeUpload);

    // OperationStatusViewModel UpdateCompanyProfile(CompanyProfileDTO companyProfile);
}
