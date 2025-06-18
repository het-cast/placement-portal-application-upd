using Microsoft.EntityFrameworkCore;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.DAL.Data;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Repository;

public class CompanyProfileRepository : GenericRepository<CompanyProfile>, ICompanyProfileRepository
{
    private readonly PlacementPortalDbContext _context;

    public CompanyProfileRepository(PlacementPortalDbContext placementPortalDbContext) : base(placementPortalDbContext)
    {
        _context = placementPortalDbContext;
    }

    // public async Task<(int TotalCount, List<CompanyProfile> Items)> GetFilteredCompanyProfiles(
    // int currentPage,
    // int pageSize,
    // string searchFilter,
    // string sortColumn,
    // string sortOrder,
    // JobFiltersDTO jobFilters)
    // {
    //     var query = _context.CompanyProfiles
    //                         .Where(c => !c.IsDeleted ?? true)
    //                         .GroupJoin(
    //                             _context.CompanyJobListings,
    //                             company => company.Id,
    //                             job => job.CompanyId,
    //                             (company, jobs) => new { Company = company, Jobs = jobs })
    //                         .SelectMany(
    //                             cj => cj.Jobs.DefaultIfEmpty(),
    //                             (cj, job) => new { Company = cj.Company, Job = job });


    //     if (!string.IsNullOrEmpty(jobFilters.JobDomain))
    //         query = query.Where(x => x.Job != null && x.Job.JobDomain == jobFilters.JobDomain);

    //     if (jobFilters.MinCgpaRequired > 0)
    //         query = query.Where(x => x.Job != null && x.Job.MinCgpaRequired >= jobFilters.MinCgpaRequired);

    //     if (jobFilters.MaxBacklogsAllowed >= 0)
    //         query = query.Where(x => x.Job != null && x.Job.MaxBacklogsAllowed <= jobFilters.MaxBacklogsAllowed);

    //     if (jobFilters.MinPackage > 0)
    //         query = query.Where(x => x.Job != null && x.Job.MinimumSalary >= jobFilters.MinPackage);

    //     if (jobFilters.MaxPackage > 0)
    //         query = query.Where(x => x.Job != null && x.Job.MaximumSalary <= jobFilters.MaxPackage);


    //     if (!string.IsNullOrEmpty(searchFilter))
    //     {
    //         var keyword = searchFilter.ToLower();
    //         query = query.Where(x =>
    //             x.Company.Name.ToLower().Contains(keyword) ||
    //             x.Company.Location.ToLower().Contains(keyword));
    //     }

    //     var companiesQuery = query
    //                             .Select(x => x.Company);

    //     companiesQuery = sortColumn?.ToLower() switch
    //     {
    //         "name" => sortOrder == "desc"
    //             ? companiesQuery.OrderByDescending(c => c.Name)
    //             : companiesQuery.OrderBy(c => c.Name),

    //         "location" => sortOrder == "desc"
    //             ? companiesQuery.OrderByDescending(c => c.Location)
    //             : companiesQuery.OrderBy(c => c.Location),

    //         "createdat" => sortOrder == "desc"
    //             ? companiesQuery.OrderByDescending(c => c.CreatedAt)
    //             : companiesQuery.OrderBy(c => c.CreatedAt),

    //         _ => sortOrder == "desc"
    //             ? companiesQuery.OrderByDescending(c => c.Id)
    //             : companiesQuery.OrderBy(c => c.Id),
    //     };

    //     int totalCount = await companiesQuery.CountAsync();

    //     List<CompanyProfile> companies = await companiesQuery
    //                                         .Skip((currentPage - 1) * pageSize)
    //                                         .Take(pageSize)
    //                                         .ToListAsync();

    //     return (totalCount, companies);
    // }

    // public async Task<(int TotalCount, List<CompanyProfile> Items)> GetFilteredCompanyProfiles(
    // int currentPage,
    // int pageSize,
    // string searchFilter,
    // string sortColumn,
    // string sortOrder,
    // JobFiltersDTO jobFilters)
    // {
    //     var query = from company in _context.CompanyProfiles
    //                 where !company.IsDeleted ?? true
    //                 join job in _context.CompanyJobListings
    //                     on company.Id equals job.CompanyId into jobGroup
    //                 from job in jobGroup.DefaultIfEmpty() // LEFT JOIN
    //                 where string.IsNullOrEmpty(searchFilter) ||
    //                     company.Name.ToLower().Contains(searchFilter.ToLower()) ||
    //                     company.Location.ToLower().Contains(searchFilter.ToLower())
    //                 where
    //                     (job == null || string.IsNullOrEmpty(jobFilters.JobDomain) || job.JobDomain == jobFilters.JobDomain) &&
    //                     (job == null || jobFilters.MinCgpaRequired <= 0 || job.MinCgpaRequired >= jobFilters.MinCgpaRequired) &&
    //                     (job == null || jobFilters.MaxBacklogsAllowed < 0 || job.MaxBacklogsAllowed <= jobFilters.MaxBacklogsAllowed) &&
    //                     (job == null || jobFilters.MinPackage <= 0 || job.MinimumSalary >= jobFilters.MinPackage) &&
    //                     (job == null || jobFilters.MaxPackage <= 0 || job.MaximumSalary <= jobFilters.MaxPackage)
    //                 select company;

    //     var companiesQuery = query.Distinct();


    //     // Sorting logic
    //     companiesQuery = sortColumn?.ToLower() switch
    //     {
    //         "name" => sortOrder == "desc"
    //             ? companiesQuery.OrderByDescending(c => c.Name)
    //             : companiesQuery.OrderBy(c => c.Name),

    //         "location" => sortOrder == "desc"
    //             ? companiesQuery.OrderByDescending(c => c.Location)
    //             : companiesQuery.OrderBy(c => c.Location),

    //         "createdat" => sortOrder == "desc"
    //             ? companiesQuery.OrderByDescending(c => c.CreatedAt)
    //             : companiesQuery.OrderBy(c => c.CreatedAt),

    //         _ => sortOrder == "desc"
    //             ? companiesQuery.OrderByDescending(c => c.Id)
    //             : companiesQuery.OrderBy(c => c.Id),
    //     };

    //     int totalCount = await companiesQuery.CountAsync();

    //     List<CompanyProfile> companies = await companiesQuery
    //         .Skip((currentPage - 1) * pageSize)
    //         .Take(pageSize)
    //         .ToListAsync();

    //     return (totalCount, companies);
    // }

    // public async Task<(int TotalCount, List<CompanyProfile> Items)> GetFilteredCompanyProfiles(
    // int currentPage,
    // int pageSize,
    // string searchFilter,
    // string sortColumn,
    // string sortOrder,
    // JobFiltersDTO jobFilters)
    // {
    //     var companiesQuery = _context.CompanyProfiles
    //         .Where(c => !c.IsDeleted ?? true)
    //         .Include(c => c.CompanyJobListings)
    //         .AsQueryable();

    //     if (!string.IsNullOrEmpty(jobFilters.JobDomain))
    //         companiesQuery = companiesQuery.Where(c => c.CompanyJobListings.Any(j => j.IsDeleted == false) && c.CompanyJobListings.Any(j => j.JobDomain == jobFilters.JobDomain));

    //     if (jobFilters.MinCgpaRequired > 0)
    //         companiesQuery = companiesQuery.Where(c => c.CompanyJobListings.Any(j => j.IsDeleted == false) && c.CompanyJobListings.Any(j => j.MinCgpaRequired >= jobFilters.MinCgpaRequired));

    //     if (jobFilters.MaxBacklogsAllowed >= 0)
    //         companiesQuery = companiesQuery.Where(c => c.CompanyJobListings.Any(j => j.IsDeleted == false) && c.CompanyJobListings.Any(j => j.MaxBacklogsAllowed <= jobFilters.MaxBacklogsAllowed));

    //     if (jobFilters.MinPackage > 0)
    //         companiesQuery = companiesQuery.Where(c => c.CompanyJobListings.Any(j => j.IsDeleted == false) && c.CompanyJobListings.Any(j => j.MinimumSalary >= jobFilters.MinPackage));

    //     if (jobFilters.MaxPackage > 0)
    //         companiesQuery = companiesQuery.Where(c => c.CompanyJobListings.Any(j => j.IsDeleted == false) && c.CompanyJobListings.Any(j => j.MaximumSalary <= jobFilters.MaxPackage));

    //     if (!string.IsNullOrEmpty(searchFilter))
    //     {
    //         var keyword = searchFilter.ToLower();
    //         companiesQuery = companiesQuery.Where(c =>
    //             c.Name.ToLower().Contains(keyword) ||
    //             c.Location.ToLower().Contains(keyword));
    //     }

    //     companiesQuery = sortColumn?.ToLower() switch
    //     {
    //         "name" => sortOrder == "desc"
    //             ? companiesQuery.OrderByDescending(c => c.Name)
    //             : companiesQuery.OrderBy(c => c.Name),

    //         "location" => sortOrder == "desc"
    //             ? companiesQuery.OrderByDescending(c => c.Location)
    //             : companiesQuery.OrderBy(c => c.Location),

    //         "createdat" => sortOrder == "desc"
    //             ? companiesQuery.OrderByDescending(c => c.CreatedAt)
    //             : companiesQuery.OrderBy(c => c.CreatedAt),

    //         _ => sortOrder == "desc"
    //             ? companiesQuery.OrderByDescending(c => c.Id)
    //             : companiesQuery.OrderBy(c => c.Id),
    //     };

    //     int totalCount = await companiesQuery.CountAsync();

    //     List<CompanyProfile> items = await companiesQuery
    //                                         .Skip((currentPage - 1) * pageSize)
    //                                         .Take(pageSize)
    //                                         .ToListAsync();

    //     return (totalCount, items);
    // }

    public async Task<(int TotalCount, List<CompanyProfile> Items)> GetFilteredCompanyProfiles(
    int currentPage,
    int pageSize,
    string searchFilter,
    string sortColumn,
    string sortOrder,
    JobFiltersDTO jobFilters)  
    {
        IQueryable<CompanyProfile> companiesQuery = _context.CompanyProfiles
            .Where(c => !c.IsDeleted ?? true)
            .Include(c => c.CompanyJobListings)
            .AsQueryable();

        // Search filter
        if (!string.IsNullOrEmpty(searchFilter))
        {
            string keyword = searchFilter.ToLower();
            companiesQuery = companiesQuery.Where(c =>
                c.Name.ToLower().Contains(keyword) ||
                c.Location.ToLower().Contains(keyword));
        }

        // Apply job filters only when any filter is applied
        if (!string.IsNullOrEmpty(jobFilters.JobDomain))
            companiesQuery = companiesQuery.Where(x => x.CompanyJobListings != null && x.CompanyJobListings.Any(j => j.JobDomain == jobFilters.JobDomain));

        if (jobFilters.MinCgpaRequired > 0)
            companiesQuery = companiesQuery.Where(x => x.CompanyJobListings != null && x.CompanyJobListings.Any(j => j.MinCgpaRequired >= jobFilters.MinCgpaRequired));

        if (jobFilters.MaxBacklogsAllowed >= 0)
            companiesQuery = companiesQuery.Where(x => x.CompanyJobListings != null && x.CompanyJobListings.Any(j => j.MaxBacklogsAllowed <= jobFilters.MaxBacklogsAllowed));

        if (jobFilters.MinPackage > 0)
            companiesQuery = companiesQuery.Where(x => x.CompanyJobListings != null && x.CompanyJobListings.Any(j => j.MinimumSalary >= jobFilters.MinPackage));

        if (jobFilters.MaxPackage > 0)
            companiesQuery = companiesQuery.Where(x => x.CompanyJobListings != null && x.CompanyJobListings.Any(j => j.MaximumSalary <= jobFilters.MaxPackage));


        // Sorting
        companiesQuery = sortColumn?.ToLower() switch
        {
            "name" => sortOrder == "desc"
                ? companiesQuery.OrderByDescending(c => c.Name)
                : companiesQuery.OrderBy(c => c.Name),

            "location" => sortOrder == "desc"
                ? companiesQuery.OrderByDescending(c => c.Location)
                : companiesQuery.OrderBy(c => c.Location),

            "createdat" => sortOrder == "desc"
                ? companiesQuery.OrderByDescending(c => c.CreatedAt)
                : companiesQuery.OrderBy(c => c.CreatedAt),

            _ => sortOrder == "desc"
                ? companiesQuery.OrderByDescending(c => c.Id)
                : companiesQuery.OrderBy(c => c.Id),
        };

        // Pagination
        int totalCount = await companiesQuery.CountAsync();
        List<CompanyProfile> items = await companiesQuery
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (totalCount, items);
    }




}
