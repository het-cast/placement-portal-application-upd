
using Microsoft.EntityFrameworkCore;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.DAL.Data;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Repository;

public class CompanyJobListingRepository : GenericRepository<CompanyJobListing>, ICompanyJobListingRepository
{
    private readonly PlacementPortalDbContext _context;

    public CompanyJobListingRepository(PlacementPortalDbContext placementPortalDbContext) : base(placementPortalDbContext)
    {
        _context = placementPortalDbContext;
    }

    public async Task<(int TotalCount, List<CompanyJobListing> Items)> GetFilteredJobListisdngs(
    int companyId,
    int currentPage,
    int pageSize,
    string searchFilter,
    string sortColumn,
    string sortOrder,
    JobFiltersDTO jobFilters)
    {
        var query = _context.CompanyJobListings
                            .Where(j => j.CompanyId == companyId
                            && (j.IsDeleted == null || j.IsDeleted == false))
                            .Join(_context.CompanyProfiles,
                                job => job.CompanyId,
                                company => company.Id,
                                (job, company) => new { Job = job, Company = company });

        // Apply search filter (company name/location)
        if (!string.IsNullOrWhiteSpace(searchFilter))
        {
            string keyword = searchFilter.ToLower();
            query = query.Where(x =>
                                x.Company.Name.ToLower().Contains(keyword) ||
                                x.Company.Location.ToLower().Contains(keyword));
        }

        // Apply job filters
        if (!string.IsNullOrEmpty(jobFilters.JobDomain))
            query = query.Where(x => x.Job.JobDomain == jobFilters.JobDomain);

        if (jobFilters.MinCgpaRequired > 0)
            query = query.Where(x => x.Job.MinCgpaRequired >= jobFilters.MinCgpaRequired);

        if (jobFilters.MaxBacklogsAllowed >= 0)
            query = query.Where(x => x.Job.MaxBacklogsAllowed <= jobFilters.MaxBacklogsAllowed);

        if (jobFilters.MinPackage > 0)
            query = query.Where(x => x.Job.MinimumSalary >= jobFilters.MinPackage);

        if (jobFilters.MaxPackage >= 0)
            query = query.Where(x => x.Job.MaximumSalary <= jobFilters.MaxPackage);

        // Sorting
        var listingsQuery = sortColumn?.ToLower() switch
        {
            "jobdomain" => sortOrder == "desc"
                ? query.OrderByDescending(x => x.Job.JobDomain)
                : query.OrderBy(x => x.Job.JobDomain),

            "companyname" => sortOrder == "desc"
                ? query.OrderByDescending(x => x.Company.Name)
                : query.OrderBy(x => x.Company.Name),

            "applicationstartdate" => sortOrder == "desc"
                ? query.OrderByDescending(x => x.Job.ApplicationStartDate)
                : query.OrderBy(x => x.Job.ApplicationStartDate),

            _ => sortOrder == "desc"
                ? query.OrderByDescending(x => x.Job.Id)
                : query.OrderBy(x => x.Job.Id),
        };

        int totalCount = await listingsQuery.CountAsync();

        var jobListings = await listingsQuery
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new CompanyJobListing
            {
                CompanyId = x.Job.CompanyId,
                GeneratedKey = x.Job.GeneratedKey,
                JobDomain = x.Job.JobDomain,
                JobProfile = x.Job.JobProfile,
                ApplicationStartDate = x.Job.ApplicationStartDate,
                ApplicationEndDate = x.Job.ApplicationEndDate,
                MinCgpaRequired = x.Job.MinCgpaRequired ?? 0,
                MaxBacklogsAllowed = x.Job.MaxBacklogsAllowed ?? 0,
                MinimumSalary = x.Job.MinimumSalary ?? 0,
                MaximumSalary = x.Job.MaximumSalary ?? 0,
                SalaryUnit = x.Job.SalaryUnit,
                Id = x.Job.Id
            })
            .ToListAsync();

        return (totalCount, jobListings);
    }

    public async Task<(int TotalCount, List<CompanyJobListing> Items)> GetFilteredJobListings(
    int companyId,
    int currentPage,
    int pageSize,
    string searchFilter,
    string sortColumn,
    string sortOrder,
    JobFiltersDTO jobFilters)
    {
        IQueryable<CompanyJobListing> query = _context.CompanyJobListings
                                                      .Where(j => j.CompanyId == companyId && j.IsDeleted == false)
                                                      .Include(j => j.Company);
        // Company Profiles already comes after being gone through this search filter
        // if (!string.IsNullOrWhiteSpace(searchFilter))
        // {
        //     string keyword = searchFilter.ToLower();

        //     query = query.Where(j => j.Company.Name.ToLower().Contains(keyword));
        // }

        if (!string.IsNullOrEmpty(jobFilters.JobDomain))
            query = query.Where(x => x.JobDomain == jobFilters.JobDomain);

        if (jobFilters.MinCgpaRequired > 0)
            query = query.Where(x => x.MinCgpaRequired >= jobFilters.MinCgpaRequired);

        if (jobFilters.MaxBacklogsAllowed >= 0)
            query = query.Where(x => x.MaxBacklogsAllowed <= jobFilters.MaxBacklogsAllowed);

        if (jobFilters.MinPackage > 0)
            query = query.Where(x => x.MinimumSalary >= jobFilters.MinPackage);

        if (jobFilters.MaxPackage >= 0)
            query = query.Where(x => x.MaximumSalary <= jobFilters.MaxPackage);

        if (!string.IsNullOrEmpty(sortColumn))
        {
            query = sortOrder == "asc" ?
                    query.OrderBy(o => EF.Property<object>(o, sortColumn)) :
                    query.OrderByDescending(o => EF.Property<object>(o, sortColumn));
        }

        int totalCount = await query.CountAsync();

        List<CompanyJobListing> jobListings = await query
                                            .Skip((currentPage - 1) * pageSize)
                                            .Take(pageSize)
                                            .Select(x => new CompanyJobListing
                                            {
                                                CompanyId = x.CompanyId,
                                                GeneratedKey = x.GeneratedKey,
                                                JobDomain = x.JobDomain,
                                                JobProfile = x.JobProfile,
                                                ApplicationStartDate = x.ApplicationStartDate,
                                                ApplicationEndDate = x.ApplicationEndDate,
                                                MinCgpaRequired = x.MinCgpaRequired ?? 0,
                                                MaxBacklogsAllowed = x.MaxBacklogsAllowed ?? 0,
                                                MinimumSalary = x.MinimumSalary ?? 0,
                                                MaximumSalary = x.MaximumSalary ?? 0,
                                                SalaryUnit = x.SalaryUnit,
                                                Id = x.Id
                                            })
                                            .ToListAsync();
        return (totalCount, jobListings);
    }


}
