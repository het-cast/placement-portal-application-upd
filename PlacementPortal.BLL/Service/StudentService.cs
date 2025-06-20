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

    public async Task<bool> CheckIfUserPerformInititalLogin()
    {
        TokenDataDTO tokenData = _globalService.GetTokenData();

        string emailOfUserLoggedIn = tokenData.Email;

        UserAccount? LoggedInUser = await _unitOfWork.AuthenticationRepository.GetFirstOrDefault(u => u.Email.ToLower().Trim() == emailOfUserLoggedIn.ToLower().Trim())!;

        if (LoggedInUser != null && LoggedInUser.IsInitialLogin == true)
        {
            return true;
        }
        return false;
    }

    public async Task<UserDetailsDTO> GetUserDetails(bool IsInitialLogin)
    {
        TokenDataDTO tokenData = _globalService.GetTokenData();
        UserDetail? studentPersonalDetails = await _unitOfWork.UserDetailsRepository.GetFirstOrDefault(ud => ud.User.Email.ToLower().Trim() == tokenData.Email.ToLower().Trim())!;
        UserDetailsDTO userDetails = new();

        if (IsInitialLogin)
        {
            if (studentPersonalDetails == null)
            {
                return new UserDetailsDTO()
                {
                    Email = tokenData.Email.ToLower().Trim()
                };
            }

            userDetails = new UserDetailsDTO
            {
                FirstName = studentPersonalDetails.FirstName ?? "",
                MiddleName = studentPersonalDetails.MiddleName ?? "",
                LastName = studentPersonalDetails.LastName ?? "",
                Email = tokenData.Email.ToLower().Trim(),
                Address = studentPersonalDetails.Address ?? "",
                Phone = studentPersonalDetails.Phone ?? 0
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
                Email = tokenData.Email.ToLower().Trim(),
                Address = studentPersonalDetails?.Address
            };
        }
        return userDetails;
    }

    public async Task<ResumeDataDTO> GetResumeDetails()
    {
        TokenDataDTO tokenData = _globalService.GetTokenData();
        Resume? resume = await _unitOfWork.ResumeRepository.GetFirstOrDefault(r => r.Student.Email == tokenData.Email.ToLower().Trim())!;
        if (resume == null)
        {
            return new ResumeDataDTO();
        }

        ResumeDataDTO resumeData = new()
        {
            OriginalFileName = resume.ResumeName,
            ResumePath = resume.ResumeFileUrl,
            StudentEmail = tokenData.Email.ToLower().Trim()
        };

        return resumeData;
    }

    public async Task<StudentAcademicDetailsDTO> GetStudentDetails()
    {
        TokenDataDTO tokenData = _globalService.GetTokenData();
        UserAccount? existingStudent = await _unitOfWork.AuthenticationRepository
            .GetFirstOrDefault(sd => sd.Email.ToLower().Trim() == tokenData.Email.ToLower().Trim())!;



        if (existingStudent == null)
        {
            return new StudentAcademicDetailsDTO();
        }

        StudentDetail? existingAcademicDetails = await _unitOfWork.StudentDetailRepository
                                                            .GetFirstOrDefault(a => existingStudent.Id == a.StudentId)!;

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

    public async Task<List<DepartmentDTO>> GetDepartments()
    {
        List<Department> departments = await _unitOfWork.DepartmentRepository.GetList(d => d.IsDeleted == false);

        List<DepartmentDTO> departmentDTOs = departments.Select(d => new DepartmentDTO
        {
            Id = d.Id,
            Name = d.Name,
            IsDeleted = d.IsDeleted
        }).ToList();

        return departmentDTOs;
    }

    public async Task<GenericReturnDTO> UpdateAcademicDetails(StudentAcademicDetailsDTO dto)
    {
        GenericReturnDTO result = new()
        {
            Success = false,
            Message = "Academic Details not updated"
        };

        TokenDataDTO tokenData = _globalService.GetTokenData();

        UserAccount? existingStudent = await _unitOfWork.AuthenticationRepository
                                                  .GetFirstOrDefault(sd => sd.Email.ToLower().Trim() == tokenData.Email.ToLower().Trim())!;

        if (existingStudent == null)
        {
            result.Message = "Student not found";
            return result;
        }

        try
        {
            StudentDetail? existingAcademicDetails = await _unitOfWork.StudentDetailRepository
                                                                .GetFirstOrDefault(a => existingStudent.Id == a.StudentId)!;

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

                GenericReturnDTO addResult = await _unitOfWork.StudentDetailRepository.Add(newAcademicDetails);
                await _unitOfWork.SaveChangesAsync();

                if (addResult.Success)
                {
                    result.Success = true;
                    result.Message = "Academic Details added successfully.";
                }
                else
                {
                    result.Message = addResult.Message;
                    return result;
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
                await _unitOfWork.SaveChangesAsync();

                if (updateResult.Success)
                {
                    result.Success = true;
                    result.Message = "Academic Details updated successfully.";
                }
                else
                {
                    result.Message = updateResult.Message;
                    return result;
                }
            }
            bool isEverythingReady = await _globalService.IsEverythingSubmittedByStudent();

            if (isEverythingReady)
            {
                bool valueChanged = await ChangeInitialLoginValueOfStudent(tokenData.Email);
                result.Data = StudentConst.RegistrationCompleted;
            }

        }
        catch (Exception ex)
        {
            result.Message = "Exception while updating/inserting: " + ex.Message;
        }

        return result;
    }

    public async Task<StudentViewModel> GetCompleteStudentDetails()
    {
        StudentAcademicDetailsDTO studentAcademicDetails = await GetStudentDetails();
        UserDetailsDTO personalDetails = await GetUserDetails(false);
        ResumeDataDTO resumeData = await GetResumeDetails();
        StudentViewModel student = new()
        {
            StudentPersonalDetails = personalDetails,
            StudentAcademicDetails = studentAcademicDetails,
            ResumeData = resumeData
        };

        return student;
    }

    public async Task<GenericReturnDTO> AddPersonalDetails(UserDetailsDTO userDetailsDTO)
    {
        GenericReturnDTO result = new()
        {
            Message = "User Details not added"
        };

        TokenDataDTO tokenData = _globalService.GetTokenData();

        UserAccount? userAccount = await _unitOfWork.AuthenticationRepository.GetFirstOrDefault(ua => ua.Email == tokenData.Email)!;

        UserDetail? existingUser = await _unitOfWork.UserDetailsRepository.GetFirstOrDefault(ud => ud.User.Email.ToLower().Trim() == userDetailsDTO.Email!.ToLower().Trim())!;

        GenericReturnDTO status = new();

        if (existingUser == null)
        {
            UserDetail newUserDetail = new()
            {
                Address = userDetailsDTO.Address,
                FirstName = userDetailsDTO.FirstName,
                MiddleName = userDetailsDTO.MiddleName,
                LastName = userDetailsDTO.LastName,
                Phone = userDetailsDTO.Phone,
                User = userAccount
            };

            status = await _unitOfWork.UserDetailsRepository.Add(newUserDetail);
        }
        else
        {
            existingUser!.CityId = 4;
            existingUser.StateId = 1;
            existingUser.Address = userDetailsDTO.Address;
            existingUser.Phone = userDetailsDTO.Phone;
            existingUser.FirstName = userDetailsDTO.FirstName;
            existingUser.MiddleName = userDetailsDTO.MiddleName;
            existingUser.LastName = userDetailsDTO.LastName;

            status = _unitOfWork.UserDetailsRepository.Update(existingUser);
        }

        await _unitOfWork.SaveChangesAsync();

        bool isEverythingReady = await _globalService.IsEverythingSubmittedByStudent();

        if (isEverythingReady)
        {
            bool valueChanged = await ChangeInitialLoginValueOfStudent(tokenData.Email);
            result.Data = StudentConst.RegistrationCompleted;
        }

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

    public async Task<GenericReturnDTO> AddResume(ResumeUploadDTO resumeUpload)
    {
        GenericReturnDTO result = new();

        try
        {
            TokenDataDTO tokenData = _globalService.GetTokenData();

            UserAccount? student = await _unitOfWork.AuthenticationRepository.GetFirstOrDefault(u => tokenData.Email.ToLower().Trim() == u.Email.ToLower().Trim());

            var isStudentRegistrationComplete = await _globalService.IsStudentRegistrationComplete();

            if (!isStudentRegistrationComplete)
            {
                result.Message = StudentConst.ShouldCompleteRegistration;
                return result;
            };

            if (student == null)
            {
                result.Message = "Resume not added Successfully";
            }

            Resume? existingResumeForStudent = await _unitOfWork.ResumeRepository.GetFirstOrDefault(r => r.StudentId == student.Id);


            if (resumeUpload.ResumeFile == null)
            {
                result.Message = "No file selected to upload";
                return result;
            }

            (string resumePath, string originalFileName) = await FileHelper.SaveResumeAsync(resumeUpload.ResumeFile);

            GenericReturnDTO taskResult = new();

            if (existingResumeForStudent == null)
            {
                var resumeToBeAdded = new Resume
                {
                    StudentId = student!.Id,
                    ResumeFileUrl = resumePath,
                    ResumeName = originalFileName,
                };

                taskResult = await _unitOfWork.ResumeRepository.Add(resumeToBeAdded);
                await _unitOfWork.SaveChangesAsync();
            }
            else
            {
                existingResumeForStudent.ResumeFileUrl = resumePath;
                existingResumeForStudent.StudentId = student!.Id;
                existingResumeForStudent.ResumeName = originalFileName;

                taskResult = _unitOfWork.ResumeRepository.Update(existingResumeForStudent);

                await _unitOfWork.SaveChangesAsync();
            }

            bool isEverythingReady = await _globalService.IsEverythingSubmittedByStudent();

            if (isEverythingReady)
            {
                bool valueChanged = await ChangeInitialLoginValueOfStudent(tokenData.Email);
                result.Data = StudentConst.RegistrationCompleted;
            }

            if (taskResult.Success)
            {
                result.Success = true;
                result.Message = "Resume added Successfully";
                return result;
            }
        }
        catch (Exception Ex)
        {

        }
        result.Message = "Resume not added Successfully";
        return result;
    }

    public async Task<bool> ChangeInitialLoginValueOfStudent(string email)
    {
        try
        {
            UserAccount? userAccount = await _unitOfWork.AuthenticationRepository.GetFirstOrDefault(u => u.Email == email)!;
            userAccount.IsInitialLogin = false;

            GenericReturnDTO result = _unitOfWork.AuthenticationRepository.Update(userAccount);
            await _unitOfWork.SaveChangesAsync();
            return result.Success;

        }
        catch (Exception)
        {
            return false;
        }
    }

}
