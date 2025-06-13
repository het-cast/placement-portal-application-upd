using System.Linq.Expressions;
using Microsoft.AspNetCore.Http;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using PlacementPortal.BLL.Enums;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Service;

public class JobApplicationService : IJobApplicationService
{
    private readonly IUnitOfWork _unitOfWork;

    private readonly IJWTService _jwtService;

    private readonly IHttpContextAccessor _httpContextAccessor;

    public JobApplicationService(IUnitOfWork unitOfWork, IJWTService jwtService, IHttpContextAccessor httpContextAccessor)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _httpContextAccessor = httpContextAccessor;
    }

    public OperationStatusViewModel SubmitJobApplicationAsync(int jobListingId)
    {
        var token = _httpContextAccessor.HttpContext.Request.Cookies["AuthToken"];
        var (email, role) = _jwtService.ValidateToken(token);

        // Validate job listing existence
        var jobListing = _unitOfWork.CompanyJobListingRepository.GetFirstOrDefault(jl => jl.Id == jobListingId);
        if (jobListing == null)
        {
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

        // Check if the student has already applied for the job
        var existingApplication = _unitOfWork.JobApplicationRepository
                                                   .GetFirstOrDefault(a => a.StudentId == student.StudentId && a.CompanyListingId == jobListingId);
        if (existingApplication != null)
        {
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
        // await _unitOfWork.SaveChangesAsync();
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
            Message = "Not applied successfully"
        };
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
}
