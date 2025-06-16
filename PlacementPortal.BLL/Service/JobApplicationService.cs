using System.Data.SqlTypes;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Http;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using PlacementPortal.BLL.Enums;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;
using Microsoft.Extensions.Logging;
using System;
using PlacementPortal.BLL.Constants;

namespace PlacementPortal.BLL.Service;

public class JobApplicationService : IJobApplicationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJWTService _jwtService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<JobApplicationService> _logger;

    public JobApplicationService(IUnitOfWork unitOfWork, IJWTService jwtService, IHttpContextAccessor httpContextAccessor, ILogger<JobApplicationService> logger)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public OperationStatusViewModel SubmitJobApplicationAsync(int jobListingId)
    {
        try
        {
            // Validate input
            if (jobListingId <= 0)
            {
                _logger.LogWarning("Invalid jobListingId provided: {JobListingId}", jobListingId);
                return new OperationStatusViewModel
                {
                    Success = false,
                    Message = "Invalid job listing ID."
                };
            }

            var token = _httpContextAccessor.HttpContext?.Request.Cookies["AuthToken"];
            if (string.IsNullOrEmpty(token))
            {
                _logger.LogWarning("No authentication token found");
                return new OperationStatusViewModel
                {
                    Success = false,
                    Message = "Authentication required."
                };
            }

            var (email, role) = _jwtService.ValidateToken(token);
            if (string.IsNullOrEmpty(email))
            {
                _logger.LogWarning("Invalid authentication token");
                return new OperationStatusViewModel
                {
                    Success = false,
                    Message = "Invalid authentication token."
                };
            }

            // Validate job listing existence
            var jobListing = _unitOfWork.CompanyJobListingRepository.GetFirstOrDefault(jl => jl.Id == jobListingId);
            if (jobListing == null)
            {
                _logger.LogWarning("Job listing not found: {JobListingId}", jobListingId);
                return new OperationStatusViewModel
                {
                    Success = false,
                    Message = "Job listing not found."
                };
            }

            // Validate student eligibility (e.g., CGPA, backlogs, etc.)
            var student = _unitOfWork.StudentDetailRepository.GetFirstOrDefault(s => s.Student.Email == email);
            if (student == null)
            {
                _logger.LogWarning("Student not found for email: {Email}", email);
                return new OperationStatusViewModel
                {
                    Success = false,
                    Message = "Student not found."
                };
            }

            if (student.Cgpa < jobListing.MinCgpaRequired || student.PendingBacklog > jobListing.MaxBacklogsAllowed)
            {
                _logger.LogInformation("Student {StudentId} does not meet eligibility criteria for job {JobListingId}. CGPA: {Cgpa}, Required: {RequiredCgpa}, Backlogs: {Backlogs}, MaxAllowed: {MaxBacklogs}",
                    student.StudentId, jobListingId, student.Cgpa, jobListing.MinCgpaRequired, student.PendingBacklog, jobListing.MaxBacklogsAllowed);
                return new OperationStatusViewModel
                {
                    Success = false,
                    Message = "Student does not meet the eligibility criteria."
                };
            }

            // Check if the student has already applied for the job
            var existingApplication = _unitOfWork.JobApplicationRepository
                                                   .GetFirstOrDefault(a => a.StudentId == student.StudentId && a.CompanyListingId == jobListingId);
            if (existingApplication != null)
            {
                _logger.LogInformation("Student {StudentId} has already applied for job {JobListingId}", student.StudentId, jobListingId);
                return new OperationStatusViewModel
                {
                    Success = false,
                    Message = "Already applied!"
                };
            }

            // Create a new job application entity
            var jobApplication = new JobApplication
            {
                StudentId = student.StudentId,
                CompanyListingId = jobListingId,
                AppliedDate = DateTime.Now,
                ApplyStatus = (int)JobApplicationEnum.NoResponse,
                ModifiedDate = DateTime.Now
            };

            // Save the application to the database
            var addResult = _unitOfWork.JobApplicationRepository.Add(jobApplication);

            if (addResult.Success)
            {
                _logger.LogInformation("Job application submitted successfully. Student: {StudentId}, Job: {JobListingId}", student.StudentId, jobListingId);
                return new OperationStatusViewModel
                {
                    Success = true,
                    Message = "Job application submitted successfully."
                };
            }

            _logger.LogError("Failed to save job application. Error: {ErrorMessage}", addResult.Message);
            return new OperationStatusViewModel
            {
                Success = false,
                Message = "Failed to submit application. Please try again."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while submitting job application for jobListingId: {JobListingId}", jobListingId);
            return new OperationStatusViewModel
            {
                Success = false,
                Message = "An unexpected error occurred. Please try again later."
            };
        }
    }

    // public PaginationDTO<JobApplicationDTO> GetPersonalApplicationsPaginated(PaginationRequestDTO paginationRequest)
    // {
    //     var token = _httpContextAccessor.HttpContext.Request.Cookies["AuthToken"];
    //     var (email, role) = _jwtService.ValidateToken(token);
    //     var student = _unitOfWork.StudentDetailRepository.GetFirstOrDefault(sd => sd.Student.Email.ToLower().Trim() == email.ToLower().Trim());
    //     Expression<Func<JobApplication, bool>> filter = a => a.IsDeleted == false || a.StudentId == student.Id;

    //     if (!string.IsNullOrEmpty(paginationRequest.SearchFilter))
    //     {
    //         string keyword = paginationRequest.SearchFilter.ToLower();
    //         filter = js =>
    //         (js.IsDeleted == false || js.IsDeleted == null) &&
    //             (js.CompanyListing.Company.Name.ToLower().Contains(keyword) ||
    //              js.CompanyListing.JobProfile.ToLower().Contains(keyword) || js.CompanyListing.JobDomain.ToLower().Contains(keyword));
    //     }

    //     Expression<Func<JobApplication, object>> orderBy;

    //     Expression<Func<JobApplication, object>> orderThenBy = j => j.Id;

    //     switch (paginationRequest.SortColumn?.ToLower())
    //     {
    //         case "createdat":
    //             orderBy = c => c.CreatedAt;
    //             break;
    //         default:
    //             orderBy = c => c.Id;
    //             break;
    //     }

    //     bool isAscending = paginationRequest.SortOrder.ToLower() == "asc";

    //     var (totalCount, companies)

    // }

    //     public PaginationDTO<StudentJobApplicationDTO> GetPersonalApplicationsPaginated(PaginationRequestDTO paginationRequest)
    // {
    //     var token = _httpContextAccessor.HttpContext.Request.Cookies["AuthToken"];
    //     var (email, role) = _jwtService.ValidateToken(token);

    //     var student = _unitOfWork.StudentDetailRepository
    //         .GetFirstOrDefault(sd => sd.Student.Email.ToLower().Trim() == email.ToLower().Trim());

    //     var (totalCount, applications) = _unitOfWork.JobApplicationRepository
    //         .GetStudentApplicationsPaginated(
    //             studentId: student.StudentId,
    //             currentPage: paginationRequest.CurrentPage,
    //             pageSize: paginationRequest.PageSize,
    //             searchFilter: paginationRequest.SearchFilter,
    //             sortColumn: paginationRequest.SortColumn,
    //             sortOrder: paginationRequest.SortOrder
    //         );

    //     return new PaginationDTO<StudentJobApplicationDTO>
    //     {
    //         Items = applications,
    //         TotalPages = (int)Math.Ceiling((double)totalCount / paginationRequest.PageSize),
    //         TotalRecords = totalCount,
    //         PageSize = paginationRequest.PageSize,
    //         CurrentPage = paginationRequest.CurrentPage,

    //     };
    // }

    public PaginationDTO<StudentJobApplicationDTO> GetPersonalApplicationsPaginated(PaginationRequestDTO paginationRequest)
    {
        try
        {
            if (paginationRequest == null)
            {
                _logger.LogWarning("Null pagination request provided");
                return new PaginationDTO<StudentJobApplicationDTO>
                {
                    Items = new List<StudentJobApplicationDTO>(),
                    TotalPages = 0,
                    TotalRecords = 0,
                    PageSize = 0,
                    CurrentPage = 0
                };
            }

            var token = _httpContextAccessor.HttpContext?.Request.Cookies["AuthToken"];
            if (string.IsNullOrEmpty(token))
            {
                _logger.LogWarning("No authentication token found for personal applications");
                return new PaginationDTO<StudentJobApplicationDTO>
                {
                    Items = new List<StudentJobApplicationDTO>(),
                    TotalPages = 0,
                    TotalRecords = 0,
                    PageSize = paginationRequest.PageSize,
                    CurrentPage = paginationRequest.CurrentPage
                };
            }

            var (email, role) = _jwtService.ValidateToken(token);
            if (string.IsNullOrEmpty(email))
            {
                _logger.LogWarning("Invalid authentication token for personal applications");
                return new PaginationDTO<StudentJobApplicationDTO>
                {
                    Items = new List<StudentJobApplicationDTO>(),
                    TotalPages = 0,
                    TotalRecords = 0,
                    PageSize = paginationRequest.PageSize,
                    CurrentPage = paginationRequest.CurrentPage
                };
            }

            var student = _unitOfWork.StudentDetailRepository
                .GetFirstOrDefault(sd => sd.Student.Email.ToLower().Trim() == email.ToLower().Trim());

            if (student == null)
            {
                _logger.LogWarning("Student not found for email: {Email}", email);
                return new PaginationDTO<StudentJobApplicationDTO>
                {
                    Items = new List<StudentJobApplicationDTO>(),
                    TotalPages = 0,
                    TotalRecords = 0,
                    PageSize = paginationRequest.PageSize,
                    CurrentPage = paginationRequest.CurrentPage
                };
            }

            var (totalCount, applications) = _unitOfWork.JobApplicationRepository
                .GetStudentApplicationsPaginated(
                    studentId: student.StudentId,
                    currentPage: paginationRequest.CurrentPage,
                    pageSize: paginationRequest.PageSize,
                    searchFilter: paginationRequest.SearchFilter,
                    sortColumn: paginationRequest.SortColumn,
                    sortOrder: paginationRequest.SortOrder
                );

            var dtoList = applications.Select(app => new StudentJobApplicationDTO
            {
                StudentId = app.StudentId,
                AppliedDate = app.AppliedDate,
                ModifiedDate = app.ModifiedDate,
                JobListingId = app.CompanyListingId,
                ApplyStatus = app.ApplyStatus,
                MinPackageOffered = app.CompanyListing.MinimumSalary ?? 0,
                MaxPackageOffered = app.CompanyListing.MaximumSalary ?? 0,
                JobDomain = app.CompanyListing.JobDomain!,
                JobProfile = app.CompanyListing.JobProfile,
                CompanyName = app.CompanyListing.Company.Name
            }).ToList();

            return new PaginationDTO<StudentJobApplicationDTO>
            {
                Items = dtoList,
                TotalPages = (int)Math.Ceiling((double)totalCount / paginationRequest.PageSize),
                TotalRecords = totalCount,
                PageSize = paginationRequest.PageSize,
                CurrentPage = paginationRequest.CurrentPage,
                StartIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + 1,
                EndIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + dtoList.Count
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting personal applications paginated");
            return new PaginationDTO<StudentJobApplicationDTO>
            {
                Items = new List<StudentJobApplicationDTO>(),
                TotalPages = 0,
                TotalRecords = 0,
                PageSize = paginationRequest?.PageSize ?? 10,
                CurrentPage = paginationRequest?.CurrentPage ?? 1
            };
        }
    }

    public PaginationDTO<StudentJobApplicationDTO> GetApplicationsForTpoPaginated(PaginationRequestDTO paginationRequest)
    {
        try
        {
            if (paginationRequest == null)
            {
                _logger.LogWarning("Null pagination request provided for TPO applications");
                return new PaginationDTO<StudentJobApplicationDTO>
                {
                    Items = new List<StudentJobApplicationDTO>(),
                    TotalPages = 0,
                    TotalRecords = 0,
                    PageSize = 0,
                    CurrentPage = 0
                };
            }

            var (totalCount, jobApplications) = _unitOfWork.JobApplicationRepository
                .GetApplicationsForTpoPaginated(
                    currentPage: paginationRequest.CurrentPage,
                    pageSize: paginationRequest.PageSize,
                    searchFilter: paginationRequest.SearchFilter,
                    sortColumn: paginationRequest.SortColumn,
                    sortOrder: paginationRequest.SortOrder
                );

            var dtoList = jobApplications.Select(app => new StudentJobApplicationDTO
            {
                ApplicationId = app.Id,
                JobProfile = app.CompanyListing.JobProfile,
                CompanyName = app.CompanyListing.Company.Name,
                StudentId = app.StudentId,
                AppliedDate = app.AppliedDate,
                ModifiedDate = app.ModifiedDate,
                JobListingId = app.CompanyListingId,
                ApplyStatus = app.ApplyStatus,
                MinPackageOffered = app.CompanyListing?.MinimumSalary ?? 0,
                MaxPackageOffered = app.CompanyListing?.MaximumSalary ?? 0,
                StudentName = app.Student.UserDetails
                    .Select(sd => $"{sd.FirstName} {sd.MiddleName} {sd.LastName}".Trim())
                    .FirstOrDefault() ?? "N/A"
            }).ToList();

            return new PaginationDTO<StudentJobApplicationDTO>
            {
                Items = dtoList,
                TotalPages = (int)Math.Ceiling((double)totalCount / paginationRequest.PageSize),
                TotalRecords = totalCount,
                PageSize = paginationRequest.PageSize,
                CurrentPage = paginationRequest.CurrentPage
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting TPO applications paginated");
            return new PaginationDTO<StudentJobApplicationDTO>
            {
                Items = new List<StudentJobApplicationDTO>(),
                TotalPages = 0,
                TotalRecords = 0,
                PageSize = paginationRequest?.PageSize ?? 10,
                CurrentPage = paginationRequest?.CurrentPage ?? 1
            };
        }
    }

    // public JobApplicationDataDTO GetApplicationDetails(int applicationId){
    //         var applicationDetails = _unitOfWork.JobApplicationRepository.GetFirstOrDefault(ja => ja.Id == applicationId);

    //         var studentDetails = _unitOfWork.StudentDetailRepository.GetFirstOrDefault(sd => sd.StudentId == applicationDetails.StudentId);

    //         var userDetails = _unitOfWork.UserDetailsRepository.GetFirstOrDefault(ud => ud.UserId == applicationDetails.StudentId);

    //         JobApplicationDataDTO applicationData = new JobApplicationDataDTO{
    //             StudentEmail = studentDetails!.Student.Email,
    //             StudentName = userDetails.FirstName + userDetails.MiddleName + userDetails.LastName
    //         }

    //     } 


    public JobApplicationDataDTO GetApplicationDetails(int applicationId)
    {
        try
        {
            if (applicationId <= 0)
            {
                _logger.LogWarning("Invalid applicationId provided: {ApplicationId}", applicationId);
                return null;
            }

            var application = _unitOfWork.JobApplicationRepository.GetFirstOrDefaultInclude(
                ja => ja.Id == applicationId,
                a => a.CompanyListing,
                a => a.CompanyListing.Company,
                a => a.Student,
                a => a.Student.UserDetails,
                a => a.Student.StudentDetails
            );

            if (application == null)
            {
                _logger.LogWarning("Application not found: {ApplicationId}", applicationId);
                return null;
            }

            var studentDetails = _unitOfWork.StudentDetailRepository.GetFirstOrDefaultInclude(
                sd => sd.StudentId == application.StudentId,
                sd => sd.BranchNavigation
            );

            var resume = _unitOfWork.ResumeRepository.GetFirstOrDefault(r => r.StudentId == application.StudentId);

            var applicationData = new JobApplicationDataDTO
            {
                StudentId = application.StudentId,
                AppliedDate = application.AppliedDate,
                ModifiedDate = application.ModifiedDate,
                JobListingId = application.CompanyListingId,
                ApplyStatus = application.ApplyStatus,
                MinPackageOffered = application.CompanyListing.MinimumSalary ?? 0,
                MaxPackageOffered = application.CompanyListing.MaximumSalary ?? 0,
                JobProfile = application.CompanyListing.JobProfile ?? "N/A",
                JobDomain = application.CompanyListing.JobDomain ?? "N/A",
                CompanyName = application.CompanyListing.Company?.Name ?? "N/A",
                StudentName = application.Student.UserDetails
                            .Select(ud => $"{ud.FirstName} {ud.MiddleName} {ud.LastName}".Trim())
                            .FirstOrDefault() ?? "N/A",
                ResumePath = resume?.ResumeFileUrl,
                ResumeFileName = resume?.ResumeName,
                StudentEmail = application.Student?.Email ?? "N/A",
                StudentDepartment = studentDetails?.BranchNavigation?.Name ?? "N/A"
            };

            return applicationData;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting application details for ID: {ApplicationId}", applicationId);
            return null;
        }
    }

    



    // public int GetActiveJobListingCount(){
    //     var activeListingCount = _unitOfWork.CompanyJobListingRepository.Count(jl => jl.IsDeleted == false);
    //     return activeListingCount;
    // }

    // public int StudentsAppliedToJobListing(){

    // }

    // public TPODashboardDTO GetDashboardDetails(string timeFilter){
    //     // var activeListingCount = _unitOfWork.CompanyJobListingRepository.Count(jl => jl.IsDeleted == false && )
    // }



}
