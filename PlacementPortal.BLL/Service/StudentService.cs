using Microsoft.AspNetCore.Http;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Service;

public class StudentService : IStudentService
{
    private IUnitOfWork _unitOfWork;

    private IJWTService _jWTService;

    private readonly IHttpContextAccessor _httpContextAccessor;

    public StudentService(IUnitOfWork unitOfWork, IJWTService jWTService, IHttpContextAccessor httpContextAccessor)
    {
        _unitOfWork = unitOfWork;
        _jWTService = jWTService;
        _httpContextAccessor = httpContextAccessor;
    }

    public bool CheckIfUserPerformInititalLogin(string token)
    {
        var claimDetails = _jWTService.ValidateToken(token);

        string emailOfUserLoggedIn = claimDetails.Item1;

        var LoggedInUser = _unitOfWork.AuthenticationRepository.GetFirstOrDefault(u => u.Email.ToLower().Trim() == emailOfUserLoggedIn.ToLower().Trim());

        if (LoggedInUser != null && LoggedInUser.IsInitialLogin == true)
        {
            return true;
        }

        return false;
    }

    public UserDetailsDTO GetUserDetails(string email, string retrievalForm)
    {
        var studentPersonalDetails = _unitOfWork.UserDetailsRepository.GetFirstOrDefault(ud => ud.User.Email.ToLower().Trim() == email.ToLower().Trim());
        UserDetailsDTO userDetails = new UserDetailsDTO();

        if (retrievalForm == "Register")
        {
            userDetails = new UserDetailsDTO
            {
                FirstName = studentPersonalDetails.FirstName,
                MiddleName = studentPersonalDetails.MiddleName,
                LastName = studentPersonalDetails.LastName,
                // Phone = (long)(studentPersonalDetails.Phone ?? null),
                Email = email.ToLower().Trim(),
                // Address = studentPersonalDetails.Address ?? 
            };
        }
        else
        {
            userDetails = new UserDetailsDTO
            {
                FirstName = studentPersonalDetails.FirstName,
                MiddleName = studentPersonalDetails.MiddleName,
                LastName = studentPersonalDetails.LastName,
                Phone = (long)(studentPersonalDetails.Phone ?? null),
                Email = email.ToLower().Trim(),
                Address = studentPersonalDetails.Address
            };
        }


        return userDetails;
    }



    public StudentAcademicDetailsDTO GetStudentDetails(string email)
    {
        var existingStudent = _unitOfWork.AuthenticationRepository
            .GetFirstOrDefault(sd => sd.Email.ToLower().Trim() == email.ToLower().Trim());

        if (existingStudent == null)
        {
            return new StudentAcademicDetailsDTO();
        }

        var existingAcademicDetails = _unitOfWork.StudentDetailRepository
               .GetFirstOrDefault(a => existingStudent.Id == a.StudentId);

        StudentAcademicDetailsDTO studentDetails = new()
        {
            EnrollementNumber = (long)existingAcademicDetails.EnrollmentNumber,
            EnrollmentYear = existingAcademicDetails.EnrollmentYear,
            SscBoard = existingAcademicDetails.SscBoard,
            HscBoard = existingAcademicDetails.HscBoard,
            Cpi = (decimal)existingAcademicDetails.Cpi,
            Cgpa = (decimal)existingAcademicDetails.Cgpa,
            SscPassingYear = existingAcademicDetails.SscPassingYear,
            SscPercentage = existingAcademicDetails.SscPercentage,
            HscPassingYear = existingAcademicDetails.HscPassingYear,
            HscPercentage = existingAcademicDetails.HscPercentage,
            DepartmentId = existingAcademicDetails.Branch,
            PendingBacklog = (int)existingAcademicDetails.PendingBacklog,
            CpiDiploma = existingAcademicDetails.CpiDiploma,
        };

        return studentDetails;


    }

    public List<DepartmentDTO> GetDepartments()
    {
        var departments = _unitOfWork.DepartmentRepository.GetList(d => d.IsDeleted == false);

        var departmentDTOs = departments.Select(d => new DepartmentDTO
        {
            Id = d.Id,
            Name = d.Name,
            IsDeleted = d.IsDeleted
        }).ToList();

        return departmentDTOs;
    }

    // public StudentAcademicDetailsDTO

    // public OperationStatusViewModel UpdateAcademicDetails(StudentAcademicDetailsDTO dto, string email)
    // {
    //     OperationStatusViewModel result = new()
    //     {
    //         Success = false,
    //         Message = "Academic Details not updated"
    //     };

    //     // Get the existing student including their academic details if separated
    //     var existingStudent = _unitOfWork.StudentDetailRepository
    //         .GetFirstOrDefault(sd => sd.Student.Email.ToLower().Trim() == email.ToLower().Trim());

    //     if(existingStudent == null){

    //     }

    //     if (existingStudent == null)
    //     {
    //         result.Message = "Student not found";
    //         return result;
    //     }

    //     try
    //     {
    //         // Assuming all properties are part of the `StudentDetail` entity
    //         existingStudent.SscPercentage = dto.SscPercentage;
    //         existingStudent.EnrollmentNumber = dto.EnrollementNumber;
    //         // existingStudent.DepartmentId = dto.DepartmentId;
    //         existingStudent.SscBoard = dto.SscBoard;
    //         existingStudent.SscPassingYear = dto.SscPassingYear;
    //         existingStudent.HscPercentage = dto.HscPercentage;
    //         existingStudent.HscBoard = dto.HscBoard;
    //         existingStudent.HscPassingYear = dto.HscPassingYear;
    //         existingStudent.CpiDiploma = dto.CpiDiploma;
    //         existingStudent.EnrollmentYear = dto.EnrollmentYear;
    //         existingStudent.Birthdate = dto.Birthdate;
    //         existingStudent.Branch = dto.Branch;
    //         existingStudent.InterestedForPlacements = dto.InterestedForPlacements;
    //         existingStudent.PlacedAlready = dto.PlacedAlready;
    //         existingStudent.BacklogAtkt = dto.BacklogAtkt;
    //         existingStudent.PendingBacklog = dto.PendingBacklog;
    //         existingStudent.Cgpa = dto.Cgpa;
    //         existingStudent.Cpi = dto.Cpi;

    //         // Update via generic repository
    //         var updateResult = _unitOfWork.StudentDetailRepository.Update(existingStudent);

    //         if (updateResult.Success)
    //         {
    //             result.Success = true;
    //             result.Message = "Academic Details updated successfully.";
    //         }
    //         else
    //         {
    //             result.Message = updateResult.Message;
    //         }
    //     }
    //     catch (Exception ex)
    //     {
    //         result.Message = "Exception while updating: " + ex.Message;
    //     }

    //     return result;
    // }

    public OperationStatusViewModel UpdateAcademicDetails(StudentAcademicDetailsDTO dto, string email)
    {
        OperationStatusViewModel result = new()
        {
            Success = false,
            Message = "Academic Details not updated"
        };

        var existingStudent = _unitOfWork.AuthenticationRepository
            .GetFirstOrDefault(sd => sd.Email.ToLower().Trim() == email.ToLower().Trim());

        if (existingStudent == null)
        {
            result.Message = "Student not found";
            return result;
        }

        try
        {
            // Try to get existing academic details
            var existingAcademicDetails = _unitOfWork.StudentDetailRepository
                .GetFirstOrDefault(a => existingStudent.Id == a.StudentId);

            if (existingAcademicDetails == null)
            {
                // Insert new academic details
                StudentDetail newAcademicDetails = new()
                {
                    StudentId = existingStudent.Id,
                    SscPercentage = dto.SscPercentage,
                    EnrollmentNumber = dto.EnrollementNumber,
                    Branch = dto.DepartmentId,
                    SscBoard = dto.SscBoard,
                    SscPassingYear = dto.SscPassingYear,
                    HscPercentage = dto.HscPercentage,
                    HscBoard = dto.HscBoard,
                    HscPassingYear = dto.HscPassingYear,
                    CpiDiploma = dto.CpiDiploma,
                    EnrollmentYear = dto.EnrollmentYear,
                    Birthdate = dto.Birthdate,
                    // Branch = dto.Branch,
                    // InterestedForPlacements = dto.InterestedForPlacements,
                    PlacedAlready = dto.PlacedAlready,
                    BacklogAtkt = dto.BacklogAtkt,
                    PendingBacklog = dto.PendingBacklog,
                    Cgpa = dto.Cgpa,
                    Cpi = dto.Cpi
                };

                var addResult = _unitOfWork.StudentDetailRepository.Add(newAcademicDetails);

                if (addResult.Success)
                {
                    result.Success = true;
                    result.Message = "Academic Details added successfully.";
                }
                else
                {
                    result.Message = addResult.Message;
                }
            }
            else
            {
                // Update existing academic details
                existingAcademicDetails.SscPercentage = dto.SscPercentage;
                existingAcademicDetails.EnrollmentNumber = dto.EnrollementNumber;
                // existingAcademicDetails.DepartmentId = dto.DepartmentId;
                existingAcademicDetails.SscBoard = dto.SscBoard;
                existingAcademicDetails.SscPassingYear = dto.SscPassingYear;
                existingAcademicDetails.HscPercentage = dto.HscPercentage;
                existingAcademicDetails.HscBoard = dto.HscBoard;
                existingAcademicDetails.HscPassingYear = dto.HscPassingYear;
                existingAcademicDetails.CpiDiploma = dto.CpiDiploma;
                existingAcademicDetails.EnrollmentYear = dto.EnrollmentYear;
                existingAcademicDetails.Birthdate = dto.Birthdate;
                existingAcademicDetails.Branch = dto.DepartmentId;
                // existingAcademicDetails.InterestedForPlacements = dto.InterestedForPlacements;
                existingAcademicDetails.PlacedAlready = dto.PlacedAlready;
                existingAcademicDetails.BacklogAtkt = dto.BacklogAtkt;
                existingAcademicDetails.PendingBacklog = dto.PendingBacklog;
                existingAcademicDetails.Cgpa = dto.Cgpa;
                existingAcademicDetails.Cpi = dto.Cpi;

                var updateResult = _unitOfWork.StudentDetailRepository.Update(existingAcademicDetails);

                if (updateResult.Success)
                {
                    result.Success = true;
                    result.Message = "Academic Details updated successfully.";
                }
                else
                {
                    result.Message = updateResult.Message;
                }
            }
        }
        catch (Exception ex)
        {
            result.Message = "Exception while updating/inserting: " + ex.Message;
        }

        return result;
    }

    public StudentViewModel GetCompleteStudentDetails(string email)
    {
        var studentAcademicDetails = GetStudentDetails(email);
        var personalDetails = GetUserDetails(email, "details");
        StudentViewModel student = new()
        {
            studentPersonalDetails = personalDetails,
            studentAcademicDetails = studentAcademicDetails
        };

        return student;
    }

    public OperationStatusViewModel AddPersonalDetails(UserDetailsDTO userDetailsDTO)
    {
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

        if (!status.Success)
        {
            result.Success = false;
            result.Message = "User Details not added Successfully";
            return result;
        }

        result.Success = true;
        result.Message = "User Details added";
        return result;
    }

    public OperationStatusViewModel AddResume(ResumeUploadDTO resumeUpload)
    {
        OperationStatusViewModel result = new OperationStatusViewModel();
        result.Success = false;

        var token = _httpContextAccessor.HttpContext.Request.Cookies["AuthToken"];

        var (email, role) = _jWTService.ValidateToken(token);

        var student = _unitOfWork.AuthenticationRepository.GetFirstOrDefault(u => email.ToLower().Trim() == u.Email.ToLower().Trim());

        if (student == null)
        {
            result.Message = "Resume not added Successfully";
        }

        var existingResumeForStudent = _unitOfWork.ResumeRepository.GetFirstOrDefault(r => r.StudentId == student.Id);

        var taskResult = new GenericReturnDTO();

        if (existingResumeForStudent == null)
        {
            var resumeToBeAdded = new Resume
            {
                StudentId = student.Id,
                ResumeFileUrl = resumeUpload.ResumePath,
                ResumeName = resumeUpload.OriginalFileName,
            };

            taskResult = _unitOfWork.ResumeRepository.Add(resumeToBeAdded);
        }
        else
        {
            existingResumeForStudent.ResumeFileUrl = resumeUpload.ResumePath;
            existingResumeForStudent.StudentId = student.Id;
            existingResumeForStudent.ResumeName = resumeUpload.OriginalFileName;

            taskResult = _unitOfWork.ResumeRepository.Update(existingResumeForStudent);
        }

        if (taskResult.Success)
        {
            result.Success = true;
            result.Message = "Resume added Successfully";
            return result;
        }

        result.Message = "Resume not added Successfully";
        return result;
    }

    // public OperationStatusViewModel UpdateCompanyProfile(CompanyProfileDTO companyProfile)
    // {
    //     throw new NotImplementedException();
    // }
}
