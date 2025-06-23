using System.Linq.Expressions;
using Microsoft.AspNetCore.Http;
using PlacementPortal.BLL.Enums;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;
using PlacementPortal.BLL.Constants;
using LinqKit;
using Microsoft.AspNetCore.Mvc;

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
        OperationStatusViewModel result = new();

        try
        {
            if (jobListingId <= 0)
            {
                result.Success = false;
                result.Message = Consts.CompanyConst.NoJobListingsFound;
                return result;
            }

            TokenDataDTO tokenData = _globalService.GetTokenData();

            if (!tokenData.IsTokenPresent)
            {
                result.Success = false;
                result.Message = Consts.GeneralConst.SessionExpired;
                return result;
            }

            bool IsStudentRegistrationComplete = await _globalService.IsStudentRegistrationComplete();

            Resume? resume = await _unitOfWork.ResumeRepository.GetFirstOrDefault(r => r.Student.Email == tokenData.Email)!;

            if (!IsStudentRegistrationComplete || resume == null)
            {
                throw new Exception(CustomExceptionConst.StudentRegistrationInComplete);
            }

            CompanyJobListing? jobListing = await _unitOfWork.CompanyJobListingRepository
                                                             .GetFirstOrDefaultInclude(jl => jl.Id == jobListingId, jl => jl.CompanyVisit!);
            if (jobListing == null)
            {
                result.Success = false;
                result.Message = Consts.NotFound(Consts.EntityConst.JobListing);
                return result;
            }

            StudentDetail? student = await _unitOfWork.StudentDetailRepository.GetFirstOrDefault(s => s.Student.Email == tokenData.Email)!;

            if (student == null)
            {
                result.Success = false;
                result.Message = Consts.NotFound(Consts.EntityConst.Student);
                return result;
            }

            if ((jobListing.CompanyVisit != null && student.Cgpa < jobListing.CompanyVisit.MinCgpaRequired) || (jobListing.CompanyVisit != null && student.PendingBacklog > jobListing.CompanyVisit.MaxBacklogsAllowed))
            {
                result.Success = false;
                result.Message = Consts.StudentConst.EligibilityCriteriaNotMet;
                return result;
            }

            JobApplication? existingApplication = await _unitOfWork.JobApplicationRepository
                                                   .GetFirstOrDefault(a => a.StudentId == student.StudentId && a.CompanyListingId == jobListingId)!;
            if (existingApplication != null)
            {
                result.Success = false;
                result.Message = Consts.JobApplicationConst.AlreadyApplied;
                return result;
            }

            JobApplication jobApplication = new()
            {
                StudentId = student.StudentId,
                CompanyListingId = jobListingId,
                AppliedDate = DateTime.Now,
                ApplyStatus = (int)JobApplicationEnum.NoResponse,
                ModifiedDate = DateTime.Now,
                CreatedAt = DateTime.Now,
                ModifiedBy = _globalService.RoleIdOfLoggedInUser(),
                CreatedBy = _globalService.RoleIdOfLoggedInUser()
            };

            GenericReturnDTO addResult = await _unitOfWork.JobApplicationRepository.Add(jobApplication);
            await _unitOfWork.SaveChangesAsync();

            if (addResult.Success)
            {
                result.Success = Consts.GeneralConst.StatusSuccess;
                result.Message = Consts.JobApplicationConst.SubmitSuccess;
                return result;
            }
            result.Success = Consts.GeneralConst.StatusFailed;
            result.Message = Consts.JobApplicationConst.SubmitFailed;
            return result;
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
                Message = Consts.GeneralConst.UnexpectedError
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
                JobProfile = app.CompanyListing.JobProfile ?? "",
                CompanyName = app.CompanyListing.Company.Name
            }).ToList();

            int startIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + 1;
            int endIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + dtoList.Count;

            return new PaginationDTO<StudentJobApplicationDTO>
            {
                Items = dtoList,
                TotalPages = (int)Math.Ceiling((double)totalCount / paginationRequest.PageSize),
                TotalRecords = totalCount,
                PageSize = paginationRequest.PageSize,
                CurrentPage = paginationRequest.CurrentPage,
                StartIndex = dtoList.Count > 0 ? startIndex : 0,
                EndIndex = dtoList.Count > 0 ? endIndex : 0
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

    public async Task<PaginationDTO<StudentJobApplicationDTO>> GetPersonalApplicationsPaginatedEnhanced(PaginationRequestDTO paginationRequest)
    {
        Expression<Func<JobApplication, bool>> whereExpression = PredicateBuilder.New<JobApplication>();

        TokenDataDTO tokenData = _globalService.GetTokenData();

        StudentDetail? student = await _unitOfWork.StudentDetailRepository
                .GetFirstOrDefault(sd => sd.Student.Email.ToLower().Trim() == tokenData.Email)!;


        whereExpression = j => j.IsDeleted == false && j.Student.Email == tokenData.Email;

        if (!string.IsNullOrEmpty(paginationRequest.SearchFilter))
        {
            string keyword = paginationRequest.SearchFilter.ToLower().Trim();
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
                FilterConst.MinPackageSort => j => j.CompanyListing.MinimumSalary ?? j.Id,
                FilterConst.MaxPackageSort => j => j.CompanyListing.MaximumSalary ?? j.Id,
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
                JobDomain = j.CompanyListing.JobDomain ?? "",
                JobListingId = j.CompanyListingId,
                JobProfile = j.CompanyListing.JobProfile ?? "",
                MaxPackageOffered = j.CompanyListing.MaximumSalary ?? 0m,
                MinPackageOffered = j.CompanyListing.MinimumSalary ?? 0m,
                StudentId = j.StudentId,
            },
            orderBy,
            orderThenBy,
            isAscending,
            paginationRequest.CurrentPage,
            paginationRequest.PageSize
        );

        int startIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + 1;
        int endIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + studentJobs.Count;

        return new PaginationDTO<StudentJobApplicationDTO>
        {
            CurrentPage = paginationRequest.CurrentPage,
            TotalPages = (int)Math.Ceiling((double)totalCount / paginationRequest.PageSize),
            PageSize = paginationRequest.PageSize,
            StartIndex = studentJobs.Count > 0 ? startIndex : 0,
            EndIndex = studentJobs.Count > 0 ? endIndex : 0,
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
                string keyword = paginationRequest.SearchFilter.ToLower().Trim();
                whereExpression = whereExpression.And(j =>
                    j.CompanyListing.Company.Name.ToLower().Contains(keyword) ||
                    (j.CompanyListing.JobProfile != null && j.CompanyListing.JobProfile.ToLower().Contains(keyword)) ||
                    (j.CompanyListing.JobDomain != null && j.CompanyListing.JobDomain.ToLower().Contains(keyword)) ||
                    j.Student.Email.ToLower().Contains(keyword) ||
                    j.Student.UserDetails.Any(ud => ud.UserId == j.StudentId && 
                                                    ud.FirstName != null && 
                                                    ud.FirstName.ToLower().Contains(keyword))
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
                    FilterConst.MinPackageSort => j => j.CompanyListing.MinimumSalary ?? j.Id,
                    FilterConst.MaxPackageSort => j => j.CompanyListing.MaximumSalary ?? j.Id,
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
                                                    .FirstOrDefault() ?? Consts.GeneralConst.NotAvailable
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

            Resume? resume = await _unitOfWork.ResumeRepository.GetFirstOrDefault(r => r.StudentId == application.StudentId)!;

            JobApplicationDataDTO applicationData = new JobApplicationDataDTO
            {
                StudentId = application.StudentId,
                AppliedDate = application.AppliedDate,
                ModifiedDate = application.ModifiedDate,
                JobListingId = application.CompanyListingId,
                ApplyStatus = application.ApplyStatus,
                MinPackageOffered = application.CompanyListing.MinimumSalary ?? 0,
                MaxPackageOffered = application.CompanyListing.MaximumSalary ?? 0,
                JobProfile = application.CompanyListing.JobProfile ?? Consts.GeneralConst.NotAvailable,
                JobDomain = application.CompanyListing.JobDomain ?? Consts.GeneralConst.NotAvailable,
                CompanyName = application.CompanyListing.Company?.Name ?? Consts.GeneralConst.NotAvailable,
                StudentName = application.Student.UserDetails
                            .Select(ud => $"{ud.FirstName} {ud.MiddleName} {ud.LastName}".Trim())
                            .FirstOrDefault() ?? Consts.GeneralConst.NotAvailable,
                ResumePath = resume?.ResumeFileUrl,
                ResumeFileName = resume?.ResumeName,
                StudentEmail = application.Student?.Email ?? Consts.GeneralConst.NotAvailable,
                StudentDepartment = studentDetails?.BranchNavigation?.Name ?? Consts.GeneralConst.NotAvailable
            };

            return applicationData;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task<OperationStatusViewModel> UpdateApplicationStatus(int applicationId, int applyStatus)
    {
        OperationStatusViewModel result = new();

        try{

            TokenDataDTO tokenData = _globalService.GetTokenData();

            UserAccount userAccount = await _unitOfWork.AuthenticationRepository.GetFirstOrDefault(ua => ua.Email == tokenData.Email)!; 

            JobApplication jobApplication = await _unitOfWork.JobApplicationRepository.GetFirstOrDefault(j => j.Id == applicationId)!;

            if(jobApplication == null){
                result.Message = Consts.JobApplicationConst.JobApplicationNotFound;
                return result;
            }

            jobApplication.ApplyStatus = applyStatus;
            jobApplication.ModifiedAt = DateTime.Now;
            jobApplication.ModifiedBy = userAccount.Id;

            GenericReturnDTO genericReturn = _unitOfWork.JobApplicationRepository.Update(jobApplication);

            await _unitOfWork.SaveChangesAsync();

            result.Success = Consts.GeneralConst.StatusSuccess;
            result.Message = Consts.JobApplicationConst.JobApplicationUpdateSuccessfully;

            return result;
        }
        catch(Exception){
            result.Message = Consts.JobApplicationConst.JobApplicationNotUpdated;

            return result;
        }
    }

}
