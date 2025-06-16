using Microsoft.EntityFrameworkCore;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.DAL.Data;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;
using Microsoft.Extensions.Logging;
using System;

namespace PlacementPortal.BLL.Repository;

public class JobApplicationRepository : GenericRepository<JobApplication>, IJobApplicationRepository
{
    private readonly PlacementPortalDbContext _context;

    public JobApplicationRepository(PlacementPortalDbContext context) : base(context)
    {
        _context = context;
    }

    // public (int TotalCount, List<StudentJobApplicationDTO> Items) GetStudentApplicationsPaginated(
    // int studentId,
    // int currentPage,
    // int pageSize,
    // string searchFilter,
    // string sortColumn,
    // string sortOrder)
    // {
    // var query = _context.JobApplications
    //     .Where(a => a.StudentId == studentId && !a.IsDeleted)
    //     .Join(_context.CompanyJobListings,
    //         app => app.CompanyListingId,
    //         job => job.Id,
    //         (app, job) => new { App = app, Job = job });

    // // Apply search filter (on job domain/profile/company name)
    // if (!string.IsNullOrEmpty(searchFilter))
    // {
    //     string keyword = searchFilter.ToLower();
    //     query = query.Where(x =>
    //         x.Job.JobProfile.ToLower().Contains(keyword) ||
    //         x.Job.JobDomain.ToLower().Contains(keyword) ||
    //         x.Job.Company.Name.ToLower().Contains(keyword));
    // }

    // // Sorting
    // query = sortColumn?.ToLower() switch
    // {
    //     "createdat" => sortOrder == "desc"
    //         ? query.OrderByDescending(x => x.App.CreatedAt)
    //         : query.OrderBy(x => x.App.CreatedAt),

    //     "modifieddate" => sortOrder == "desc"
    //         ? query.OrderByDescending(x => x.App.ModifiedDate)
    //         : query.OrderBy(x => x.App.ModifiedDate),

    //     _ => sortOrder == "desc"
    //         ? query.OrderByDescending(x => x.App.Id)
    //         : query.OrderBy(x => x.App.Id)
    // };

    // int totalCount = query.Count();

    // var result = query
    //     .Skip((currentPage - 1) * pageSize)
    //     .Take(pageSize)
    //     .Select(x => new StudentJobApplicationDTO
    //     {
    //         StudentId = x.App.StudentId,
    //         AppliedDate = x.App.AppliedDate,
    //         ModifiedDate = x.App.ModifiedDate,
    //         JobListingId = x.App.CompanyListingId,
    //         ApplyStatus = x.App.ApplyStatus,
    //         MinPackageOffered = x.Job.MinimumSalary ?? 0,
    //         MaxPackageOffered = x.Job.MaximumSalary ?? 0,
    //         CompanyName = x.Job.Company.Name,
    //         JobDomain = x.Job.JobDomain,
    //         JobProfile = x.Job.JobProfile
        
    //     })
    //     .ToList();

    // return (totalCount, result);
    // }

    public (int TotalCount, List<JobApplication> Items) GetStudentApplicationsPaginated(
    int studentId,
    int currentPage,
    int pageSize,
    string searchFilter,
    string sortColumn,
    string sortOrder)
{
    try
    {
        if (studentId <= 0)
        {
            return (0, new List<JobApplication>());
        }

        if (currentPage <= 0 || pageSize <= 0)
        {
            _logger.LogWarning("Invalid pagination parameters. CurrentPage: {CurrentPage}, PageSize: {PageSize}", currentPage, pageSize);
            return (0, new List<JobApplication>());
        }

        var query = _context.JobApplications
            .Include(a => a.CompanyListing)
            .ThenInclude(c => c.Company)
            .Where(a => a.StudentId == studentId && !a.IsDeleted);

        // Apply search filter
        if (!string.IsNullOrEmpty(searchFilter))
        {
            string keyword = searchFilter.ToLower();
            query = query.Where(x =>
                x.CompanyListing.JobProfile.ToLower().Contains(keyword) ||
                x.CompanyListing.JobDomain.ToLower().Contains(keyword) ||
                x.CompanyListing.Company.Name.ToLower().Contains(keyword));
        }

        // Sorting
        query = sortColumn?.ToLower() switch
        {
            "createdat" => sortOrder == "desc"
                ? query.OrderByDescending(x => x.CreatedAt)
                : query.OrderBy(x => x.CreatedAt),

            "modifieddate" => sortOrder == "desc"
                ? query.OrderByDescending(x => x.ModifiedDate)
                : query.OrderBy(x => x.ModifiedDate),

            _ => sortOrder == "desc"
                ? query.OrderByDescending(x => x.Id)
                : query.OrderBy(x => x.Id)
        };

        int totalCount = query.Count();

        var items = query
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return (totalCount, items);
    }
    catch (DbUpdateException ex)
    {
        _logger.LogError(ex, "Database update error occurred while getting student applications for studentId: {StudentId}", studentId);
        throw;
    }
    catch (InvalidOperationException ex)
    {
        _logger.LogError(ex, "Invalid operation error occurred while getting student applications for studentId: {StudentId}", studentId);
        throw;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Unexpected error occurred while getting student applications for studentId: {StudentId}", studentId);
        throw;
    }
}

    public (int TotalCount, List<JobApplication> Items) GetApplicationsForTpoPaginated(
    int currentPage,
    int pageSize,
    string searchFilter,
    string sortColumn,
    string sortOrder)
{
    try
    {
        if (currentPage <= 0 || pageSize <= 0)
        {
            _logger.LogWarning("Invalid pagination parameters. CurrentPage: {CurrentPage}, PageSize: {PageSize}", currentPage, pageSize);
            return (0, new List<JobApplication>());
        }

        var query = _context.JobApplications
            .Include(a => a.CompanyListing)
                .ThenInclude(cl => cl.Company)
            .Include(a => a.Student)
                .ThenInclude(ua => ua.UserDetails)
            .Include(a => a.Student)
                .ThenInclude(ua => ua.StudentDetails)
            .Where(a => !a.IsDeleted);

        // 🔍 Search Filter
        if (!string.IsNullOrEmpty(searchFilter))
        {
            var keyword = searchFilter.ToLower();

            query = query.Where(a =>
                a.Student.UserDetails.Any(sd =>
                    sd.FirstName.ToLower().Contains(keyword) ||
                    sd.MiddleName.ToLower().Contains(keyword) ||
                    sd.LastName.ToLower().Contains(keyword)) ||
                a.Student.Email.ToLower().Contains(keyword) ||
                a.CompanyListing.JobProfile.ToLower().Contains(keyword) ||
                a.CompanyListing.Company.Name.ToLower().Contains(keyword));
        }

        // 🔃 Sorting
        query = sortColumn?.ToLower() switch
        {
            "createdat" => sortOrder == "desc"
                ? query.OrderByDescending(a => a.CreatedAt)
                : query.OrderBy(a => a.CreatedAt),

            "modifieddate" => sortOrder == "desc"
                ? query.OrderByDescending(a => a.ModifiedDate)
                : query.OrderBy(a => a.ModifiedDate),

            _ => sortOrder == "desc"
                ? query.OrderByDescending(a => a.Id)
                : query.OrderBy(a => a.Id)
        };

        // 📄 Pagination
        int totalCount = query.Count();

        var result = query
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return (totalCount, result);
    }
    catch (DbUpdateException ex)
    {
        _logger.LogError(ex, "Database update error occurred while getting TPO applications");
        throw;
    }
    catch (InvalidOperationException ex)
    {
        _logger.LogError(ex, "Invalid operation error occurred while getting TPO applications");
        throw;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Unexpected error occurred while getting TPO applications");
        throw;
    }
}




}
