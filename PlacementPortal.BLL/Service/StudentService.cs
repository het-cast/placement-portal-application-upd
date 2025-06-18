using Microsoft.AspNetCore.Http;
using Org.BouncyCastle.Crypto.Engines;
using PlacementPortal.BLL.Constants;
using PlacementPortal.BLL.Helper;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Service;

public class StudentService : IStudentService
{
    private readonly IUnitOfWork _unitOfWork;

    private readonly IJWTService _jWTService;

    private readonly IGlobalService _globalService;
    public StudentService(IUnitOfWork unitOfWork, IJWTService jWTService, IGlobalService globalService)
    {
        _unitOfWork = unitOfWork;
        _jWTService = jWTService;
        _globalService = globalService;
    }

    public bool CheckIfUserPerformInititalLogin(string token)
    {
        (string, string) claimDetails = _jWTService.ValidateToken(token);

        string emailOfUserLoggedIn = claimDetails.Item1;

        UserAccount? LoggedInUser = _unitOfWork.AuthenticationRepository.GetFirstOrDefault(u => u.Email.ToLower().Trim() == emailOfUserLoggedIn.ToLower().Trim());

        if (LoggedInUser != null && LoggedInUser.IsInitialLogin == true)
        {
            return true;
        }

        return false;
    }

    public UserDetailsDTO GetUserDetails(string email, bool IsInitialLogin)
    {
        UserDetail? studentPersonalDetails = _unitOfWork.UserDetailsRepository.GetFirstOrDefault(ud => ud.User.Email.ToLower().Trim() == email.ToLower().Trim());
        UserDetailsDTO userDetails = new();

        if (IsInitialLogin)
        {
            if (studentPersonalDetails == null)
            {
                return new UserDetailsDTO();
            }

            userDetails = new UserDetailsDTO
            {
                FirstName = studentPersonalDetails.FirstName ?? "",
                MiddleName = studentPersonalDetails.MiddleName ?? "",
                LastName = studentPersonalDetails.LastName ?? "",
                Email = email.ToLower().Trim(),
            };
        }
        else
        {
            userDetails = new UserDetailsDTO
            {
                FirstName = studentPersonalDetails?.FirstName,
                MiddleName = studentPersonalDetails?.MiddleName,
                LastName = studentPersonalDetails?.LastName,
                Phone = studentPersonalDetails?.Phone ?? null,
                Email = email.ToLower().Trim(),
                Address = studentPersonalDetails?.Address
            };
        }
        return userDetails;
    }

    public StudentAcademicDetailsDTO GetStudentDetails(string email)
    {
        UserAccount? existingStudent = _unitOfWork.AuthenticationRepository
            .GetFirstOrDefault(sd => sd.Email.ToLower().Trim() == email.ToLower().Trim());



        if (existingStudent == null)
        {
            return new StudentAcademicDetailsDTO();
        }

        StudentDetail? exitingStudentDetails = _unitOfWork.StudentDetailRepository
                                                          .GetFirstOrDefault(sd => sd.StudentId == existingStudent.Id);

        StudentDetail? existingAcademicDetails = _unitOfWork.StudentDetailRepository
                                                            .GetFirstOrDefault(a => existingStudent.Id == a.StudentId);

        if (existingAcademicDetails == null)
        {
            return new StudentAcademicDetailsDTO();
        }

        StudentAcademicDetailsDTO studentDetails = new()
        {
            EnrollementNumber = existingAcademicDetails.EnrollmentNumber ?? 0,
            EnrollmentYear = existingAcademicDetails.EnrollmentYear,
            SscBoard = existingAcademicDetails.SscBoard,
            HscBoard = existingAcademicDetails.HscBoard,
            Cpi = existingAcademicDetails.Cpi ?? 0,
            Cgpa = existingAcademicDetails.Cgpa ?? 0,
            SscPassingYear = existingAcademicDetails.SscPassingYear,
            SscPercentage = existingAcademicDetails.SscPercentage,
            HscPassingYear = existingAcademicDetails.HscPassingYear,
            HscPercentage = existingAcademicDetails.HscPercentage,
            DepartmentId = existingAcademicDetails.Branch,
            PendingBacklog = existingAcademicDetails.PendingBacklog ?? 0,
            CpiDiploma = existingAcademicDetails.CpiDiploma,
        };

        return studentDetails;
    }

    public List<DepartmentDTO> GetDepartments()
    {
        List<Department> departments = _unitOfWork.DepartmentRepository.GetList(d => d.IsDeleted == false);

        List<DepartmentDTO> departmentDTOs = departments.Select(d => new DepartmentDTO
        {
            Id = d.Id,
            Name = d.Name,
            IsDeleted = d.IsDeleted
        }).ToList();

        return departmentDTOs;
    }

    public OperationStatusViewModel UpdateAcademicDetails(StudentAcademicDetailsDTO dto, string email)
    {
        OperationStatusViewModel result = new()
        {
            Success = false,
            Message = "Academic Details not updated"
        };

        UserAccount? existingStudent = _unitOfWork.AuthenticationRepository
                                                  .GetFirstOrDefault(sd => sd.Email.ToLower().Trim() == email.ToLower().Trim());

        if (existingStudent == null)
        {
            result.Message = "Student not found";
            return result;
        }

        try
        {
            StudentDetail? existingAcademicDetails = _unitOfWork.StudentDetailRepository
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
                    PlacedAlready = dto.PlacedAlready,
                    BacklogAtkt = dto.BacklogAtkt,
                    PendingBacklog = dto.PendingBacklog,
                    Cgpa = dto.Cgpa,
                    Cpi = dto.Cpi
                };

                GenericReturnDTO addResult = _unitOfWork.StudentDetailRepository.Add(newAcademicDetails);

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
                existingAcademicDetails.SscBoard = dto.SscBoard;
                existingAcademicDetails.SscPassingYear = dto.SscPassingYear;
                existingAcademicDetails.HscPercentage = dto.HscPercentage;
                existingAcademicDetails.HscBoard = dto.HscBoard;
                existingAcademicDetails.HscPassingYear = dto.HscPassingYear;
                existingAcademicDetails.CpiDiploma = dto.CpiDiploma;
                existingAcademicDetails.EnrollmentYear = dto.EnrollmentYear;
                existingAcademicDetails.Birthdate = dto.Birthdate;
                existingAcademicDetails.Branch = dto.DepartmentId;
                existingAcademicDetails.PlacedAlready = dto.PlacedAlready;
                existingAcademicDetails.BacklogAtkt = dto.BacklogAtkt;
                existingAcademicDetails.PendingBacklog = dto.PendingBacklog;
                existingAcademicDetails.Cgpa = dto.Cgpa;
                existingAcademicDetails.Cpi = dto.Cpi;

                GenericReturnDTO updateResult = _unitOfWork.StudentDetailRepository.Update(existingAcademicDetails);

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
        StudentAcademicDetailsDTO studentAcademicDetails = GetStudentDetails(email);
        UserDetailsDTO personalDetails = GetUserDetails(email, false);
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

        UserDetail? existingUser = _unitOfWork.UserDetailsRepository.GetFirstOrDefault(ud => ud.User.Email.ToLower().Trim() == userDetailsDTO.Email.ToLower().Trim());

        // This below two fields City and State are to be removed
        existingUser!.CityId = 4;
        existingUser.StateId = 1;
        existingUser.Address = userDetailsDTO.Address;
        existingUser.Phone = userDetailsDTO.Phone;
        existingUser.FirstName = userDetailsDTO.FirstName;
        existingUser.MiddleName = userDetailsDTO.MiddleName;
        existingUser.LastName = userDetailsDTO.LastName;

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

    public async Task<OperationStatusViewModel> AddResume(ResumeUploadDTO resumeUpload)
    {
        OperationStatusViewModel result = new()
        {
            Success = false
        };

        TokenDataDTO tokenData = _globalService.GetTokenData();

        UserAccount? student = _unitOfWork.AuthenticationRepository.GetFirstOrDefault(u => tokenData.Email.ToLower().Trim() == u.Email.ToLower().Trim());

        var isStudentRegistrationComplete = _globalService.IsStudentRegistrationComplete();

        if (!isStudentRegistrationComplete)
        {
            result.Message = StudentConst.ShouldCompleteRegistration;
            return result;
        };

        if (student == null)
        {
            result.Message = "Resume not added Successfully";
        }

        Resume? existingResumeForStudent = _unitOfWork.ResumeRepository.GetFirstOrDefault(r => r.StudentId == student.Id);


        if (resumeUpload.ResumeFile == null)
        {
            result.Message = "No file selected to upload";
            return result;
        }

        (string resumePath, string originalFileName) = await FileHelper.SaveResumeAsync(resumeUpload.ResumeFile);

        GenericReturnDTO taskResult = new GenericReturnDTO();

        if (existingResumeForStudent == null)
        {
            var resumeToBeAdded = new Resume
            {
                StudentId = student!.Id,
                ResumeFileUrl = resumeUpload.ResumePath!,
                ResumeName = resumeUpload.OriginalFileName!,
            };

            taskResult = _unitOfWork.ResumeRepository.Add(resumeToBeAdded);
        }
        else
        {
            existingResumeForStudent.ResumeFileUrl = resumeUpload.ResumePath!;
            existingResumeForStudent.StudentId = student!.Id;
            existingResumeForStudent.ResumeName = resumeUpload.OriginalFileName!;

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
}
