using System.Linq.Expressions;
using PlacementPortal.BLL.Constants;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Service;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;

    public DashboardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TPODashboardDTO> GetTPODashboardDetails(string dateSelect)
    {
        int activeJobListings = await GetActiveJobListingCount(dateSelect);
        int activeStudents = await GetStudentCount(dateSelect);
        int applicationsCount = await GetApplicationsCount(dateSelect);
        int companiesCount = await GetCompaniesCount(dateSelect);

        TPODashboardDTO tPODashboard = new()
        {
            ActiveJobListings = activeJobListings,
            CompaniesCount = companiesCount,
            Students = activeStudents,
            TotalApplications = applicationsCount
        };

        return tPODashboard;
    }

    public async Task<StudentDashboardDTO> GetStudentDashboardDetails(string dateSelect)
    {
        int UpcomingJobRoles = await GetUpcomingJobRoles();

        StudentDashboardDTO studentDashboard = new()
        {
            UpcomingJobRoles = UpcomingJobRoles,
        };

        return studentDashboard;
    }

    public async Task<int> GetActiveJobListingCount(string dateSelect)
    {
        DateTime today = DateTime.Today;
        
        Expression<Func<CompanyJobListing, bool>> countQuery = dateSelect switch
        {
            DateFilterConst.Last7Days => jl => jl.IsDeleted == false && jl.CreatedAt >= today.AddDays(-7),
            DateFilterConst.Last30Days => jl => jl.IsDeleted == false && jl.CreatedAt >= today.AddDays(-30),
            DateFilterConst.CurrentMonth => jl => jl.IsDeleted == false && jl.CreatedAt.Year == today.Year && jl.CreatedAt.Month == today.Month,
            DateFilterConst.PreviousMonth => jl => jl.IsDeleted == false &&
                                           jl.CreatedAt.Year == (today.Month == 1 ? today.Year - 1 : today.Year) &&
                                           jl.CreatedAt.Month == (today.Month == 1 ? 12 : today.Month - 1),
            DateFilterConst.CurrentYear => jl => jl.IsDeleted == false && jl.CreatedAt.Year == today.Year,
            DateFilterConst.All or null or "" => jl => jl.IsDeleted == false,
            _ => throw new ArgumentException($"Invalid date filter: {dateSelect}")
        };

        // Execute the query using the dynamically built expression
        return await _unitOfWork.CompanyJobListingRepository.Count(countQuery);
    }

    public async Task<int> GetStudentCount(string dateSelect)
    {
        DateTime today = DateTime.Today;

        Expression<Func<StudentDetail, bool>> countQuery = dateSelect switch
        {
            DateFilterConst.Last7Days => sd => sd.CreatedAt >= today.AddDays(-7),
            DateFilterConst.CurrentMonth => sd => sd.CreatedAt.Year >= today.Year && sd.CreatedAt.Month == today.Month,
            DateFilterConst.PreviousMonth => sd =>
                                           sd.CreatedAt.Year == (today.Month == 1 ? today.Year - 1 : today.Year) &&
                                           sd.CreatedAt.Month == (today.Month == 1 ? 12 : today.Month - 1),
            DateFilterConst.CurrentYear => sd => sd.CreatedAt.Year >= today.Year,
            DateFilterConst.All or null or "" => sd => true,
            _ => throw new ArgumentException($"Invalid date filter: {dateSelect}")
        };

        return await _unitOfWork.StudentDetailRepository.Count(countQuery);
    }

    public async Task<int> GetApplicationsCount(string dateSelect)
    {
        DateTime today = DateTime.Today;

        Expression<Func<JobApplication, bool>> countQuery = dateSelect switch
        {
            DateFilterConst.Last7Days => ja => ja.CreatedAt >= today.AddDays(-7),
            DateFilterConst.CurrentMonth => ja => ja.CreatedAt.Year >= today.Year && ja.CreatedAt.Month == today.Month,
            DateFilterConst.PreviousMonth => ja =>
                                           ja.CreatedAt.Year == (today.Month == 1 ? today.Year - 1 : today.Year) &&
                                           ja.CreatedAt.Month == (today.Month == 1 ? 12 : today.Month - 1),
            DateFilterConst.CurrentYear => ja => ja.CreatedAt.Year >= today.Year,
            DateFilterConst.All or null or "" => ja => true,
            _ => throw new ArgumentException($"Invalid date filter: {dateSelect}")
        };

        return await _unitOfWork.JobApplicationRepository.Count(countQuery);
    }

    public async Task<int> GetCompaniesCount(string dateSelect)
    {
        DateTime today = DateTime.Today;

        Expression<Func<CompanyProfile, bool>> countQuery = dateSelect switch
        {
            DateFilterConst.Last7Days => cp => cp.IsDeleted == false && cp.CreatedAt >= today.AddDays(-7),
            DateFilterConst.CurrentMonth => cp => cp.IsDeleted == false && cp.CreatedAt.Year >= today.Year && cp.CreatedAt.Month == today.Month,
            DateFilterConst.PreviousMonth => cp =>
                                           cp.CreatedAt.Year == (today.Month == 1 ? today.Year - 1 : today.Year) &&
                                           cp.CreatedAt.Month == (today.Month == 1 ? 12 : today.Month - 1),
            DateFilterConst.CurrentYear => cp => cp.IsDeleted == false && cp.CreatedAt.Year >= today.Year,
            DateFilterConst.All or null or "" => cp => cp.IsDeleted == false && true,
            _ => throw new ArgumentException($"Invalid date filter: {dateSelect}")
        };

        return await _unitOfWork.CompanyProfileRepository.Count(countQuery);
    }

    public async Task<int> GetUpcomingJobRoles()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today); 

        Expression<Func<CompanyJobListing, bool>> countQuery = jl => (jl.ApplicationEndDate >= today || jl.ApplicationStartDate >= today) && jl.IsDeleted == false;

        return await _unitOfWork.CompanyJobListingRepository.Count(countQuery);
    }

}
