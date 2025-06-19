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

    public async Task<(int TotalCount, List<JobApplication> Items)> GetStudentApplicationsPaginated(
    int studentId,
    int currentPage,
    int pageSize,
    string searchFilter,
    string sortColumn,
    string sortOrder)
    {
        if (studentId <= 0)
        {
            return (0, new List<JobApplication>());
        }

        if (currentPage <= 0 || pageSize <= 0)
        {
            return (0, new List<JobApplication>());
        }

        var query = _context.JobApplications
                            .Include(a => a.CompanyListing)
                            .ThenInclude(c => c.Company)
                            .Where(a => a.StudentId == studentId && !a.IsDeleted);

        if (!string.IsNullOrEmpty(searchFilter))
        {
            string keyword = searchFilter.ToLower();
            query = query.Where(x =>
                x.CompanyListing.JobProfile!.ToLower().Contains(keyword) ||
                x.CompanyListing.JobDomain!.ToLower().Contains(keyword) ||
                x.CompanyListing.Company.Name.ToLower().Contains(keyword));
        }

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

        int totalCount = await query.CountAsync();

        List<JobApplication> items = await query
                                            .Skip((currentPage - 1) * pageSize)
                                            .Take(pageSize)
                                            .ToListAsync();

        return (totalCount, items);
    }

    public async Task<(int TotalCount, List<JobApplication> Items)> GetApplicationsForTpoPaginated(
    int currentPage,
    int pageSize,
    string searchFilter,
    string sortColumn,
    string sortOrder)
    {
        if (currentPage <= 0 || pageSize <= 0)
        {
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

        int totalCount = await query.CountAsync();

        List<JobApplication> result = await query
                                            .Skip((currentPage - 1) * pageSize)
                                            .Take(pageSize)
                                            .ToListAsync();

        return (totalCount, result);
    }
}
