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
using LinqKit;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Runtime.CompilerServices;

namespace PlacementPortal.BLL.Service;

public class JobApplicationService : IJobApplicationService
{
    private readonly IUnitOfWork _unitOfWork;

    private readonly IJWTService _jwtService;

    private readonly IHttpContextAccessor _httpContextAccessor;

    private readonly IGlobalService _globalService;


    public JobApplicationService(IUnitOfWork unitOfWork, IJWTService jwtService, IHttpContextAccessor httpContextAccessor, IGlobalService globalService)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _httpContextAccessor = httpContextAccessor;
        _globalService = globalService;
    }

    public async Task<OperationStatusViewModel> SubmitJobApplicationAsync(int jobListingId)
    {

        try
        {
            if (jobListingId <= 0)
            {
                return new OperationStatusViewModel
                {
                    Success = false,
                    Message = "Invalid job listing ID."
                };
            }


            TokenDataDTO tokenData = _globalService.GetTokenData();

            if (!tokenData.IsTokenPresent)
            {
                return new OperationStatusViewModel
                {
                    Success = false,
                    Message = "Session Expired! Log In Again."
                };
            }

            bool IsStudentRegistrationComplete = await _globalService.IsStudentRegistrationComplete();

            Resume? resume = await _unitOfWork.ResumeRepository.GetFirstOrDefault(r => r.Student.Email == tokenData.Email);

            if (!IsStudentRegistrationComplete || resume == null)
            {
                throw new Exception(CustomExceptionConst.StudentRegistrationInComplete);
            }

            CompanyJobListing? jobListing = await _unitOfWork.CompanyJobListingRepository.GetFirstOrDefault(jl => jl.Id == jobListingId)!;
            if (jobListing == null)
            {
                return new OperationStatusViewModel
                {
                    Success = false,
                    Message = "Job listing not found."
                };
            }

            StudentDetail? student = await _unitOfWork.StudentDetailRepository.GetFirstOrDefault(s => s.Student.Email == tokenData.Email)!;
            if (student == null)
            {
                return new OperationStatusViewModel
                {
                    Success = false,
                    Message = "Student not found."
                };
            }

            if (student.Cgpa < jobListing.MinCgpaRequired || student.PendingBacklog > jobListing.MaxBacklogsAllowed)
            {
                return new OperationStatusViewModel
                {
                    Success = false,
                    Message = "Student does not meet the eligibility criteria."
                };
            }

            JobApplication? existingApplication = await _unitOfWork.JobApplicationRepository
                                                   .GetFirstOrDefault(a => a.StudentId == student.StudentId && a.CompanyListingId == jobListingId)!;
            if (existingApplication != null)
            {
                return new OperationStatusViewModel
                {
                    Success = false,
                    Message = "Already applied!"
                };
            }

            JobApplication jobApplication = new()
            {
                StudentId = student.StudentId,
                CompanyListingId = jobListingId,
                AppliedDate = DateTime.Now,
                ApplyStatus = (int)JobApplicationEnum.NoResponse,
                ModifiedDate = DateTime.Now
            };

            GenericReturnDTO addResult = await _unitOfWork.JobApplicationRepository.Add(jobApplication);
            await _unitOfWork.SaveChangesAsync();

            if (addResult.Success)
            {
                return new OperationStatusViewModel
                {
                    Success = true,
                    Message = "Job application submitted successfully."
                };
            }
            return new OperationStatusViewModel
            {
                Success = false,
                Message = "Failed to submit application. Please try again."
            };
        }
        catch (Exception ex)
        {
            if (ex.Message == CustomExceptionConst.StudentRegistrationInComplete)
            {
                return new OperationStatusViewModel
                {
                    Success = false,
                    Message = StudentConst.ShouldCompleteRegistration
                };
            }

            return new OperationStatusViewModel
            {
                Success = false,
                Message = "An unexpected error occurred. Please try again later."
            };
        }
    }

    public async Task<PaginationDTO<StudentJobApplicationDTO>> GetPersonalApplicationsPaginated(PaginationRequestDTO paginationRequest)
    {
        try
        {
            if (paginationRequest == null)
            {
                return new PaginationDTO<StudentJobApplicationDTO>
                {
                    Items = new List<StudentJobApplicationDTO>(),
                    TotalPages = 0,
                    TotalRecords = 0,
                    PageSize = 0,
                    CurrentPage = 0
                };
            }

            string? token = _httpContextAccessor.HttpContext?.Request.Cookies["AuthToken"];
            if (string.IsNullOrEmpty(token))
            {
                return new PaginationDTO<StudentJobApplicationDTO>
                {
                    Items = new List<StudentJobApplicationDTO>(),
                    TotalPages = 0,
                    TotalRecords = 0,
                    PageSize = paginationRequest.PageSize,
                    CurrentPage = paginationRequest.CurrentPage
                };
            }

            (string email, string role) = _jwtService.ValidateToken(token);
            if (string.IsNullOrEmpty(email))
            {
                return new PaginationDTO<StudentJobApplicationDTO>
                {
                    Items = new List<StudentJobApplicationDTO>(),
                    TotalPages = 0,
                    TotalRecords = 0,
                    PageSize = paginationRequest.PageSize,
                    CurrentPage = paginationRequest.CurrentPage
                };
            }

            StudentDetail? student = await _unitOfWork.StudentDetailRepository
                .GetFirstOrDefault(sd => sd.Student.Email.ToLower().Trim() == email.ToLower().Trim())!;

            if (student == null)
            {
                return new PaginationDTO<StudentJobApplicationDTO>
                {
                    Items = new List<StudentJobApplicationDTO>(),
                    TotalPages = 0,
                    TotalRecords = 0,
                    PageSize = paginationRequest.PageSize,
                    CurrentPage = paginationRequest.CurrentPage
                };
            }

            (int totalCount, List<JobApplication> applications) = await _unitOfWork.JobApplicationRepository
                                                                                    .GetStudentApplicationsPaginated(
                                                                                        studentId: student.StudentId,
                                                                                        currentPage: paginationRequest.CurrentPage,
                                                                                        pageSize: paginationRequest.PageSize,
                                                                                        searchFilter: paginationRequest.SearchFilter,
                                                                                        sortColumn: paginationRequest.SortColumn,
                                                                                        sortOrder: paginationRequest.SortOrder
                                                                                    );

            List<StudentJobApplicationDTO> dtoList = applications.Select(app => new StudentJobApplicationDTO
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

    public async Task<PaginationDTO<StudentJobApplicationDTO>> GetPersonalApplicationsPaginatedEnhanced(PaginationRequestDTO paginationRequest)
    {
        Expression<Func<JobApplication, bool>> whereExpression = PredicateBuilder.New<JobApplication>();

        TokenDataDTO tokenData = _globalService.GetTokenData();

        StudentDetail? student = await _unitOfWork.StudentDetailRepository
                .GetFirstOrDefault(sd => sd.Student.Email.ToLower().Trim() == tokenData.Email)!;


        whereExpression = j => j.IsDeleted == false && j.Student.Email == tokenData.Email;

        if (!string.IsNullOrEmpty(paginationRequest.SearchFilter))
        {
            string keyword = paginationRequest.SearchFilter.ToLower();
            whereExpression = whereExpression.And(j =>
                j.CompanyListing.Company.Name.ToLower().Contains(keyword) ||
                j.CompanyListing.JobProfile!.ToLower().Contains(keyword) ||
                j.CompanyListing.JobDomain!.ToLower().Contains(keyword)
            );
        }


        bool isAscending = paginationRequest.SortOrder.Equals(FilterConst.Ascending);

        Expression<Func<JobApplication, object>> orderBy = j => j.Id;

        if (!string.IsNullOrEmpty(paginationRequest.SortColumn))
        {
            orderBy = paginationRequest.SortColumn switch
            {
                FilterConst.IdSort => j => j.Id,
                FilterConst.CompanyNameSort => j => j.CompanyListing.Company.Name,
                FilterConst.MinPackageSort => j => j.CompanyListing.MinimumSalary,
                FilterConst.MaxPackageSort => j => j.CompanyListing.MaximumSalary,
                FilterConst.CreatedAtSort => j => j.CreatedAt,
                _ => j => j.Id
            };
        }

        Expression<Func<JobApplication, object>> orderThenBy = j => j.Id;

        (int totalCount, List<StudentJobApplicationDTO> studentJobs) = await _unitOfWork.JobApplicationRepository.GetListPaginated(
            whereExpression,
            j => new StudentJobApplicationDTO
            {
                AppliedDate = j.CreatedAt,
                ApplicationId = j.Id,
                ApplyStatus = j.ApplyStatus,
                CompanyName = j.CompanyListing.Company.Name,
                JobDomain = j.CompanyListing.JobDomain,
                JobListingId = j.CompanyListingId,
                JobProfile = j.CompanyListing.JobProfile,
                MaxPackageOffered = (decimal)j.CompanyListing.MaximumSalary,
                MinPackageOffered = (decimal)j.CompanyListing.MinimumSalary,
                StudentId = j.StudentId,
            },
            orderBy,
            orderThenBy,
            isAscending,
            paginationRequest.CurrentPage,
            paginationRequest.PageSize
        );

        return new PaginationDTO<StudentJobApplicationDTO>
        {
            CurrentPage = paginationRequest.CurrentPage,
            TotalPages = (int)Math.Ceiling((double)totalCount / paginationRequest.PageSize),
            PageSize = paginationRequest.PageSize,
            StartIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + 1,
            EndIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + studentJobs.Count,
            Items = studentJobs,
            TotalRecords = totalCount
        };

    }
    public async Task<PaginationDTO<StudentJobApplicationDTO>> GetApplicationsForTpoPaginated(PaginationRequestDTO paginationRequest, int statusFilter)
    {
        try
        {
            Expression<Func<JobApplication, bool>> whereExpression = PredicateBuilder.New<JobApplication>();

            whereExpression = j => j.IsDeleted == false;

            if (!string.IsNullOrEmpty(paginationRequest.SearchFilter))
            {
                string keyword = paginationRequest.SearchFilter.ToLower();
                whereExpression = whereExpression.And(j =>
                    j.CompanyListing.Company.Name.ToLower().Contains(keyword) ||
                    j.CompanyListing.JobProfile!.ToLower().Contains(keyword) ||
                    j.CompanyListing.JobDomain!.ToLower().Contains(keyword)
                );
            }

            if (statusFilter > 0)
            {
                whereExpression = whereExpression.And(
                    j => j.ApplyStatus == statusFilter
                );
            }

            bool isAscending = paginationRequest.SortOrder.Equals(FilterConst.Ascending);

            Expression<Func<JobApplication, object>> orderBy = j => j.StudentId;

            if (!string.IsNullOrEmpty(paginationRequest.SortColumn))
            {
                orderBy = paginationRequest.SortColumn switch
                {
                    FilterConst.IdSort => j => j.Id,
                    FilterConst.StudentIdSort => j => j.StudentId,
                    FilterConst.CompanyNameSort => j => j.CompanyListing.Company.Name,
                    FilterConst.MinPackageSort => j => j.CompanyListing.MinimumSalary,
                    FilterConst.MaxPackageSort => j => j.CompanyListing.MaximumSalary,
                    FilterConst.CreatedAtSort => j => j.CreatedAt,
                    _ => j => j.Id
                };
            }

            Expression<Func<JobApplication, object>> orderThenBy = j => j.Id;

            (int totalCount, List<StudentJobApplicationDTO> applications) = await _unitOfWork.JobApplicationRepository
                                            .GetListPaginated(
                                                whereExpression,
                                                j => new StudentJobApplicationDTO
                                                {
                                                    ApplicationId = j.Id,
                                                    JobProfile = j.CompanyListing.JobProfile!,
                                                    CompanyName = j.CompanyListing.Company.Name,
                                                    StudentId = j.StudentId,
                                                    AppliedDate = j.AppliedDate,
                                                    ModifiedDate = j.ModifiedDate,
                                                    JobListingId = j.CompanyListingId,
                                                    ApplyStatus = j.ApplyStatus,
                                                    MinPackageOffered = j.CompanyListing.MinimumSalary ?? 0,
                                                    MaxPackageOffered = j.CompanyListing.MaximumSalary ?? 0,
                                                    StudentName = j.Student.UserDetails
                                                    .Select(sd => $"{sd.FirstName} {sd.MiddleName} {sd.LastName}".Trim())
                                                    .FirstOrDefault() ?? "N/A"
                                                },
                                                orderBy,
                                                orderThenBy,
                                                isAscending,
                                                paginationRequest.CurrentPage,
                                                paginationRequest.PageSize
                                            );
            return new PaginationDTO<StudentJobApplicationDTO>
            {
                CurrentPage = paginationRequest.CurrentPage,
                TotalPages = (int)Math.Ceiling((double)totalCount / paginationRequest.PageSize),
                PageSize = paginationRequest.PageSize,
                StartIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + 1,
                EndIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + applications.Count,
                Items = applications,
                TotalRecords = totalCount
            };

        }
        catch (Exception)
        {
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

    // public async Task<PaginationDTO<StudentJobApplicationDTO>> GetApplicationsForTpoPaginated(PaginationRequestDTO paginationRequest)
    // {
    //     try
    //     {
    //         if (paginationRequest == null)
    //         {
    //             return new PaginationDTO<StudentJobApplicationDTO>
    //             {
    //                 Items = new List<StudentJobApplicationDTO>(),
    //                 TotalPages = 0,
    //                 TotalRecords = 0,
    //                 PageSize = 0,
    //                 CurrentPage = 0
    //             };
    //         }

    //         (int totalCount, List<JobApplication> jobApplications) = await _unitOfWork.JobApplicationRepository
    //                                                                                     .GetApplicationsForTpoPaginated(
    //                                                                                         currentPage: paginationRequest.CurrentPage,
    //                                                                                         pageSize: paginationRequest.PageSize,
    //                                                                                         searchFilter: paginationRequest.SearchFilter,
    //                                                                                         sortColumn: paginationRequest.SortColumn,
    //                                                                                         sortOrder: paginationRequest.SortOrder
    //                                                                                     );

    //         List<StudentJobApplicationDTO> dtoList = jobApplications.Select(app => new StudentJobApplicationDTO
    //         {
    //             ApplicationId = app.Id,
    //             JobProfile = app.CompanyListing.JobProfile!,
    //             CompanyName = app.CompanyListing.Company.Name,
    //             StudentId = app.StudentId,
    //             AppliedDate = app.AppliedDate,
    //             ModifiedDate = app.ModifiedDate,
    //             JobListingId = app.CompanyListingId,
    //             ApplyStatus = app.ApplyStatus,
    //             MinPackageOffered = app.CompanyListing?.MinimumSalary ?? 0,
    //             MaxPackageOffered = app.CompanyListing?.MaximumSalary ?? 0,
    //             StudentName = app.Student.UserDetails
    //                 .Select(sd => $"{sd.FirstName} {sd.MiddleName} {sd.LastName}".Trim())
    //                 .FirstOrDefault() ?? "N/A"
    //         }).ToList();

    //         return new PaginationDTO<StudentJobApplicationDTO>
    //         {
    //             Items = dtoList,
    //             TotalPages = (int)Math.Ceiling((double)totalCount / paginationRequest.PageSize),
    //             TotalRecords = totalCount,
    //             PageSize = paginationRequest.PageSize,
    //             CurrentPage = paginationRequest.CurrentPage
    //         };
    //     }
    //     catch (Exception ex)
    //     {
    //         return new PaginationDTO<StudentJobApplicationDTO>
    //         {
    //             Items = new List<StudentJobApplicationDTO>(),
    //             TotalPages = 0,
    //             TotalRecords = 0,
    //             PageSize = paginationRequest?.PageSize ?? 10,
    //             CurrentPage = paginationRequest?.CurrentPage ?? 1
    //         };
    //     }
    // }

    public async Task<JobApplicationDataDTO> GetApplicationDetails(int applicationId)
    {
        try
        {
            if (applicationId <= 0)
            {
                return null;
            }

            JobApplication application = await _unitOfWork.JobApplicationRepository.GetFirstOrDefaultInclude(
                                                            ja => ja.Id == applicationId,
                                                            a => a.CompanyListing,
                                                            a => a.CompanyListing.Company,
                                                            a => a.Student,
                                                            a => a.Student.UserDetails,
                                                            a => a.Student.StudentDetails
                                                        );

            if (application == null)
            {
                return null;
            }

            var studentDetails = await _unitOfWork.StudentDetailRepository.GetFirstOrDefaultInclude(
                sd => sd.StudentId == application.StudentId,
                sd => sd.BranchNavigation
            );

            Resume? resume = await _unitOfWork.ResumeRepository.GetFirstOrDefault(r => r.StudentId == application.StudentId);

            JobApplicationDataDTO applicationData = new JobApplicationDataDTO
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
            return null;
        }
    }
}
