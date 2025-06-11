using System.Buffers;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Service;

public class CompanyService : ICompanyService
{
    private readonly IUnitOfWork _unitOfWork;

    public CompanyService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

    }

    // public PaginationDTO<CompanyProfile> GetCompanyProfilesPaginated(int currentPage, int pageSize, string searchFilter, string sortColumn, string sortOrder){

    // }

    public PaginationDTO<CompanyJobListingDTO> GetCompanyJobListingsPaginated(int companyId, int currentPage, int pageSize, string searchFilter, string sortColumn, string sortOrder)
    {
        Expression<Func<CompanyJobListing, bool>> filter = jl => jl.CompanyId == companyId && jl.IsDeleted == false;

        if (!string.IsNullOrEmpty(searchFilter))
        {
            string keyword = searchFilter.ToLower();
            filter = jl =>
                (jl.IsDeleted == false) &&
                (jl.JobProfile.ToLower().Contains(keyword) ||
                    jl.JobDomain.ToLower().Contains(keyword)
                );
        }

        Expression<Func<CompanyJobListing, object>> orderThenBy = jl => jl.Id;
        Expression<Func<CompanyJobListing, object>> orderBy = (sortColumn?.ToLower()) switch
        {
            "jobDomain" => jl => jl.JobDomain,
            "jobProfile" => jl => jl.JobProfile,
            "createdat" => jl => jl.CreatedAt,
            _ => jl => jl.Id,
        };

        bool isAscending = sortOrder?.ToLower() == "asc";

        var (totalCount, companyJobListings) = _unitOfWork.CompanyJobListingRepository.GetListPaginated(
            expression: filter,
            selector: jl => new CompanyJobListingDTO
            {
                CompanyId = jl.CompanyId,
                JobDomain = jl.JobDomain,
                JobProfie = jl.JobProfile,
                ApplicationStartDate = jl.ApplicationStartDate,
                ApplicationEndDate = jl.ApplicationEndDate,
                MaximumSalary = jl.MaximumSalary,
                MinimumSalary = jl.MinimumSalary,
                MaxBacklogsAllowed = jl.MaxBacklogsAllowed,
                MinCgpaRequired = jl.MinCgpaRequired,
                UniqueGeneratedKey = jl.GeneratedKey,
                SalaryUnit = jl.SalaryUnit
            },
            orderBy : orderBy,
            orderThenBy : orderThenBy,
            sortOrder : isAscending,
            currentPage : currentPage,
            pageSize : pageSize
        );

        return new PaginationDTO<CompanyJobListingDTO>
        {
            Items = companyJobListings,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
            TotalRecords = totalCount,
            PageSize = pageSize,
            CurrentPage = currentPage
        };
    }

    public PaginationDTO<CompanyProfileDTO> GetCompanyProfilesPaginated(int currentPage, int pageSize, string searchFilter, string sortColumn, string sortOrder)
    {
        Expression<Func<CompanyProfile, bool>> filter = c => c.IsDeleted == false || c.IsDeleted == null;

        if (!string.IsNullOrEmpty(searchFilter))
        {
            string keyword = searchFilter.ToLower();
            filter = c =>
                (c.IsDeleted == false || c.IsDeleted == null) &&
                (c.Name.ToLower().Contains(keyword) ||
                 c.Location.ToLower().Contains(keyword));
        }

        Expression<Func<CompanyProfile, object>> orderBy;
        Expression<Func<CompanyProfile, object>> orderThenBy = c => c.Id; // fallback secondary order

        switch (sortColumn?.ToLower())
        {
            case "name":
                orderBy = c => c.Name;
                break;
            case "location":
                orderBy = c => c.Location;
                break;
            case "createdat":
                orderBy = c => c.CreatedAt;
                break;
            default:
                orderBy = c => c.Id;
                break;
        }

        bool isAscending = sortOrder?.ToLower() == "asc";

        var (totalCount, companies) = _unitOfWork.CompanyProfileRepository.GetListPaginated(
            expression: filter,
            selector: c => new CompanyProfileDTO
            {
                CompanyId = c.Id,
                Name = c.Name,
                CompanyWebsite = c.CompanyWebsite,
                Description = c.Description,
                Location = c.Location
            },
            orderBy: orderBy,
            orderThenBy: orderThenBy,
            sortOrder: isAscending,
            currentPage: currentPage,
            pageSize: pageSize
        );

        return new PaginationDTO<CompanyProfileDTO>
        {
            Items = companies,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
            TotalRecords = totalCount,
            PageSize = pageSize,
            CurrentPage = currentPage
        };
    }


    public GenericReturnDTO AddCompanyProfile(CompanyProfileDTO companyProfile)
    {
        GenericReturnDTO result = new GenericReturnDTO
        {
            Success = false
        };

        // Check if company already exists
        var existingCompany = _unitOfWork.CompanyProfileRepository
            .GetFirstOrDefault(c => c.Name.ToLower().Trim() == companyProfile.Name.ToLower().Trim());

        if (existingCompany != null)
        {
            result.Message = "Company already exists";
            return result;
        }

        // Create new company entity
        CompanyProfile company = new CompanyProfile
        {
            Name = companyProfile.Name,
            CompanyWebsite = companyProfile.CompanyWebsite,
            Description = companyProfile.Description,
            Location = companyProfile.Location
        };

        // Add to DB and save
        _unitOfWork.CompanyProfileRepository.Add(company);
        // _unitOfWork.Save();

        result.Success = true;
        result.Message = "Company profile added successfully";
        result.Data = company.Id; // Assuming you have this in your ViewModel

        return result;
    }

    public OperationStatusViewModel AddJobListings(List<CompanyJobListingDTO> jobListings)
    {
        OperationStatusViewModel result = new OperationStatusViewModel();
        result.Success = false;

        if (jobListings == null || jobListings.First().CompanyId <= 0)
        {
            result.Message = "No Job Profiles to be added";
            return result;
        }

        var companyJobListings = jobListings.Select(jl => new CompanyJobListing
        {
            CompanyId = jl.CompanyId,
            ApplicationStartDate = jl.ApplicationStartDate,
            ApplicationEndDate = jl.ApplicationEndDate,
            MaxBacklogsAllowed = jl.MaxBacklogsAllowed,
            JobDomain = jl.JobDomain,
            JobProfile = jl.JobProfie,
            MinCgpaRequired = jl.MinCgpaRequired,
            MinimumSalary = jl.MinimumSalary,
            MaximumSalary = jl.MaximumSalary,
            SalaryUnit = jl.SalaryUnit,
        }).ToList();

        var operationResult = _unitOfWork.CompanyJobListingRepository.AddRange(companyJobListings);

        if (operationResult.Success)
        {
            result.Success = true;
            result.Message = "Job Profiles added Successfully";
            return result;
        }

        result.Message = "Job Profiles not added successfully";
        return result;
    }

    public CompanyProfileDTO GetCompanyDetailById(int companyId)
    {
        OperationStatusViewModel result = new OperationStatusViewModel();
        result.Success = false;

        var existingCompanyProfile = _unitOfWork.CompanyProfileRepository.GetFirstOrDefault(c => c.IsDeleted == false);

        if (existingCompanyProfile == null)
        {
            result.Message = "Company does not exist.";
            return new CompanyProfileDTO();
        }

        var companyData = new CompanyProfileDTO
        {
            CompanyId = existingCompanyProfile.Id,
            CompanyWebsite = existingCompanyProfile.CompanyWebsite,
            Location = existingCompanyProfile.Location,
            Description = existingCompanyProfile.Description,
            Name = existingCompanyProfile.Name
        };

        return companyData;
    }
}
