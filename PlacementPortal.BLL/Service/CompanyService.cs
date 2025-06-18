using System.Buffers;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using LinqKit;

namespace PlacementPortal.BLL.Service;

public class CompanyService : ICompanyService
{
    private readonly IUnitOfWork _unitOfWork;

    private readonly IJWTService _jWTService;



    public CompanyService(IUnitOfWork unitOfWork, IJWTService jWTService)
    {
        _unitOfWork = unitOfWork;
        _jWTService = jWTService;
    }

    // 
    

    public PaginationDTO<CompanyJobListingDTO> GetCompanyJobListingsPaginated(int companyId, int currentPage, int pageSize, string searchFilter, string sortColumn, string sortOrder, JobFiltersDTO jobFilters)
    {
        (int totalCount, List<CompanyJobListing> jobListings) = _unitOfWork.CompanyJobListingRepository
            .GetFilteredJobListings(companyId, currentPage, pageSize, searchFilter, sortColumn, sortOrder, jobFilters);

        List<CompanyJobListingDTO> jobListingsDTO = jobListings.Select(x => new CompanyJobListingDTO
        {
            JobListingId = x.Id,
            CompanyId = x.CompanyId,
            UniqueGeneratedKey = x.GeneratedKey,
            JobDomain = x.JobDomain,
            JobProfie = x.JobProfile,
            ApplicationStartDate = x.ApplicationStartDate,
            ApplicationEndDate = x.ApplicationEndDate,
            MinCgpaRequired = x.MinCgpaRequired ?? 0,
            MaxBacklogsAllowed = x.MaxBacklogsAllowed ?? 0,
            MinimumSalary = x.MinimumSalary ?? 0,
            MaximumSalary = x.MaximumSalary ?? 0,
            SalaryUnit = x.SalaryUnit
        }).ToList();

        return new PaginationDTO<CompanyJobListingDTO>
        {
            Items = jobListingsDTO,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
            TotalRecords = totalCount,
            PageSize = pageSize,
            CurrentPage = currentPage,
            StartIndex = (currentPage - 1) * pageSize + 1,
            EndIndex = (currentPage - 1) * pageSize + jobListings.Count
        };
    }

    public PaginationDTO<CompanyJobListingDTO> GetJobListingsPaginated(int companyId, PaginationRequestDTO paginationRequest)
    {

        Expression<Func<CompanyJobListing, bool>> expression = jl => jl.CompanyId == companyId && jl.IsDeleted == true;

        (int totalCount, List<CompanyJobListingDTO> jobListingsPaginated) = _unitOfWork.CompanyJobListingRepository.GetListPaginated(
            expression,
            x => new CompanyJobListingDTO()
            {
                JobListingId = x.Id,
                CompanyId = x.CompanyId,
                UniqueGeneratedKey = x.GeneratedKey,
                JobDomain = x.JobDomain,
                JobProfie = x.JobProfile,
                ApplicationStartDate = x.ApplicationStartDate,
                ApplicationEndDate = x.ApplicationEndDate,
                MinCgpaRequired = x.MinCgpaRequired ?? 0,
                MaxBacklogsAllowed = x.MaxBacklogsAllowed ?? 0,
                MinimumSalary = x.MinimumSalary ?? 0,
                MaximumSalary = x.MaximumSalary ?? 0,
                SalaryUnit = x.SalaryUnit
            },
            jl => jl.Id,
            jl => jl.JobProfile,
            true,
            paginationRequest.CurrentPage,
            paginationRequest.PageSize
        );

        return new PaginationDTO<CompanyJobListingDTO>
        {
            StartIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + 1,
            EndIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + jobListingsPaginated.Count,
            CurrentPage = paginationRequest.CurrentPage,
            TotalPages = (int)Math.Ceiling((double)totalCount / paginationRequest.PageSize),
            Items = jobListingsPaginated,
            TotalRecords = totalCount
        };
    }


    // public PaginationDTO<CompanyJobListingDTO> GetCompanyJobListingsPaginated(int companyId, int currentPage, int pageSize, string searchFilter, string sortColumn, string sortOrder, JobFiltersDTO jobFilters)
    // {
    //     Expression<Func<CompanyJobListing, bool>> filter = jl => jl.CompanyId == companyId && jl.IsDeleted == false;

    //     if (!string.IsNullOrEmpty(searchFilter))
    //     {
    //         string keyword = searchFilter.ToLower();
    //         filter = jl =>
    //             (jl.IsDeleted == false) &&
    //             (jl.JobProfile.ToLower().Contains(keyword) ||
    //                 jl.JobDomain.ToLower().Contains(keyword)
    //             );
    //     }

    //     Expression<Func<CompanyJobListing, object>> orderThenBy = jl => jl.Id;
    //     Expression<Func<CompanyJobListing, object>> orderBy = (sortColumn?.ToLower()) switch
    //     {
    //         "jobDomain" => jl => jl.JobDomain,
    //         "jobProfile" => jl => jl.JobProfile,
    //         "createdat" => jl => jl.CreatedAt,
    //         _ => jl => jl.Id,
    //     };

    //     bool isAscending = sortOrder?.ToLower() == "asc";

    //     var (totalCount, companyJobListings) = _unitOfWork.CompanyJobListingRepository.GetListPaginated(
    //         expression: filter,
    //         selector: jl => new CompanyJobListingDTO
    //         {
    //             CompanyId = jl.CompanyId,
    //             JobDomain = jl.JobDomain,
    //             JobProfie = jl.JobProfile,
    //             ApplicationStartDate = jl.ApplicationStartDate,
    //             ApplicationEndDate = jl.ApplicationEndDate,
    //             MaximumSalary = jl.MaximumSalary,
    //             MinimumSalary = jl.MinimumSalary,
    //             MaxBacklogsAllowed = jl.MaxBacklogsAllowed,
    //             MinCgpaRequired = jl.MinCgpaRequired,
    //             UniqueGeneratedKey = jl.GeneratedKey,
    //             SalaryUnit = jl.SalaryUnit
    //         },
    //         orderBy: orderBy,
    //         orderThenBy: orderThenBy,
    //         sortOrder: isAscending,
    //         currentPage: currentPage,
    //         pageSize: pageSize
    //     );

    //     return new PaginationDTO<CompanyJobListingDTO>
    //     {
    //         Items = companyJobListings,
    //         TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
    //         TotalRecords = totalCount,
    //         PageSize = pageSize,
    //         CurrentPage = currentPage
    //     };
    // }


    // public PaginationDTO<CompanyProfileDTO> GetCompanyProfilesPaginated(int currentPage, int pageSize, string searchFilter, string sortColumn, string sortOrder, JobFiltersDTO jobFilters)
    // {
    //     Expression<Func<CompanyProfile, bool>> filter = c => c.IsDeleted == false || c.IsDeleted == null;

    //     if (!string.IsNullOrEmpty(searchFilter))
    //     {
    //         string keyword = searchFilter.ToLower();
    //         filter = c =>
    //             (c.IsDeleted == false || c.IsDeleted == null) &&
    //             (c.Name.ToLower().Contains(keyword) ||
    //              c.Location.ToLower().Contains(keyword));
    //     }

    //     Expression<Func<CompanyProfile, object>> orderBy;
    //     Expression<Func<CompanyProfile, object>> orderThenBy = c => c.Id; // fallback secondary order

    //     switch (sortColumn?.ToLower())
    //     {
    //         case "name":
    //             orderBy = c => c.Name;
    //             break;
    //         case "location":
    //             orderBy = c => c.Location;
    //             break;
    //         case "createdat":
    //             orderBy = c => c.CreatedAt;
    //             break;
    //         default:
    //             orderBy = c => c.Id;
    //             break;
    //     }

    //     bool isAscending = sortOrder?.ToLower() == "asc";

    //     var (totalCount, companies) = _unitOfWork.CompanyProfileRepository.GetListPaginated(
    //         expression: filter,
    //         selector: c => new CompanyProfileDTO
    //         {
    //             CompanyId = c.Id,
    //             Name = c.Name,
    //             CompanyWebsite = c.CompanyWebsite,
    //             Description = c.Description,
    //             Location = c.Location
    //         },
    //         orderBy: orderBy,
    //         orderThenBy: orderThenBy,
    //         sortOrder: isAscending,
    //         currentPage: currentPage,
    //         pageSize: pageSize
    //     );

    //     return new PaginationDTO<CompanyProfileDTO>
    //     {
    //         Items = companies,
    //         TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
    //         TotalRecords = totalCount,
    //         PageSize = pageSize,
    //         CurrentPage = currentPage
    //     };
    // }

    public PaginationDTO<CompanyProfileDTO> GetCompanyProfilesPaginated(int currentPage, int pageSize, string searchFilter, string sortColumn, string sortOrder, JobFiltersDTO jobFilters)
    {

        (int totalCount, List<CompanyProfile> companies) = _unitOfWork.CompanyProfileRepository
                                                 .GetFilteredCompanyProfiles(currentPage, pageSize, searchFilter, sortColumn, sortOrder, jobFilters);

        List<CompanyProfileDTO> companiesDTO = companies.Select(c => new CompanyProfileDTO
        {
            CompanyId = c.Id,
            Name = c.Name,
            CompanyWebsite = c.CompanyWebsite,
            Description = c.Description,
            Location = c.Location
        }).ToList();

        return new PaginationDTO<CompanyProfileDTO>
        {
            Items = companiesDTO,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
            TotalRecords = totalCount,
            PageSize = pageSize,
            CurrentPage = currentPage,
            StartIndex = (currentPage - 1) * pageSize + 1,
            EndIndex = (currentPage - 1) * pageSize + companiesDTO.Count
        };
    }

    public GenericReturnDTO AddCompanyProfile(CompanyProfileDTO companyProfile)
    {
        GenericReturnDTO result = new()
        {
            Success = false
        };

        // Check if company already exists
        CompanyProfile? existingCompany = _unitOfWork.CompanyProfileRepository
            .GetFirstOrDefault(c => c.Name.ToLower().Trim() == companyProfile.Name.ToLower().Trim());

        if (existingCompany != null)
        {
            result.Message = "Company already exists";
            return result;
        }

        CompanyProfile company = new CompanyProfile
        {
            Name = companyProfile.Name,
            CompanyWebsite = companyProfile.CompanyWebsite,
            Description = companyProfile.Description,
            Location = companyProfile.Location
        };

        _unitOfWork.CompanyProfileRepository.Add(company);

        result.Success = true;
        result.Message = "Company profile added successfully";
        result.Data = company.Id; // Assuming you have this in your ViewModel

        return result;
    }

    public OperationStatusViewModel UpdateCompanyProfile(CompanyProfileDTO companyProfile, int companyId)
    {

        OperationStatusViewModel result = new OperationStatusViewModel();
        companyProfile.CompanyId = companyId;
        CompanyProfile? existingCompany = _unitOfWork.CompanyProfileRepository
            .GetFirstOrDefault(c => (c.Name.ToLower().Trim() == companyProfile.Name.ToLower().Trim() ||
                                     c.CompanyWebsite.ToLower().Trim() == companyProfile.CompanyWebsite.ToLower().Trim()) && c.Id != companyId);

        if (existingCompany != null)
        {
            result.Message = "Company Already exists with this details";
            return result;
        }

        CompanyProfile? targetedCompany = _unitOfWork.CompanyProfileRepository
                                         .GetFirstOrDefault(c => c.Id == companyId);

        if (targetedCompany != null)
        {
            targetedCompany.CompanyWebsite = companyProfile.CompanyWebsite;
            targetedCompany.Name = companyProfile.Name;
            targetedCompany.Location = companyProfile.Location;
            targetedCompany.Description = companyProfile.Description;
        }

        GenericReturnDTO operationResult = _unitOfWork.CompanyProfileRepository.Update(targetedCompany);

        result.Success = operationResult.Success;
        if (result.Success)
        {
            result.Message = "Company Profile Updated Successfully";
            return result;
        }

        result.Message = "Company Profile not updated successfully";
        return result;
    }

    public OperationStatusViewModel UpdateJobListings(List<CompanyJobListingDTO> jobListings)
    {
        OperationStatusViewModel result = new();

        if (jobListings == null || !jobListings.Any() || jobListings.First().CompanyId <= 0)
        {
            result.Message = "No Job Profiles to be updated";
            return result;
        }

        int companyId = jobListings.First().CompanyId;

        List<CompanyJobListing> existingListings = _unitOfWork.CompanyJobListingRepository
                                          .GetList(x => x.CompanyId == companyId && x.IsDeleted == false)
                                          .ToList();

        // Prepare mappings of existing and incoming
        var existingMap = existingListings.ToDictionary(x => $"{x.JobProfile.ToLower()}-{x.JobDomain.ToLower()}");
        var incomingMap = jobListings.ToDictionary(x => $"{x.JobProfie.ToLower()}-{x.JobDomain.ToLower()}");

        List<CompanyJobListing> toAdd = new List<CompanyJobListing>();
        List<CompanyJobListing> toUpdate = new List<CompanyJobListing>();
        List<CompanyJobListing> toDelete = new List<CompanyJobListing>();

        foreach (var dto in jobListings)
        {
            // var key = $"{dto.JobProfie.ToLower()}-{dto.JobDomain.ToLower()}";
            string key = dto.UniqueGeneratedKey;

            if (existingMap.ContainsKey(key))
            {
                // Update existing
                CompanyJobListing entity = existingMap[key];
                entity.ApplicationStartDate = dto.ApplicationStartDate;
                entity.ApplicationEndDate = dto.ApplicationEndDate;
                entity.MinCgpaRequired = dto.MinCgpaRequired;
                entity.MaxBacklogsAllowed = dto.MaxBacklogsAllowed;
                entity.MinimumSalary = dto.MinimumSalary;
                entity.MaximumSalary = dto.MaximumSalary;
                entity.SalaryUnit = dto.SalaryUnit;
                toUpdate.Add(entity);
            }
            else
            {
                // Add new
                CompanyJobListing newEntity = new()
                {
                    CompanyId = dto.CompanyId,
                    ApplicationStartDate = dto.ApplicationStartDate,
                    ApplicationEndDate = dto.ApplicationEndDate,
                    MinCgpaRequired = dto.MinCgpaRequired,
                    MaxBacklogsAllowed = dto.MaxBacklogsAllowed,
                    JobDomain = dto.JobDomain,
                    JobProfile = dto.JobProfie,
                    MinimumSalary = dto.MinimumSalary,
                    MaximumSalary = dto.MaximumSalary,
                    SalaryUnit = dto.SalaryUnit,
                    IsDeleted = false
                };
                toAdd.Add(newEntity);
            }
        }

        // 4. Find and mark deletions
        foreach (var key in existingMap.Keys)
        {
            if (!incomingMap.ContainsKey(key))
            {
                CompanyJobListing entity = existingMap[key];
                entity.IsDeleted = true;
                toUpdate.Add(entity); // We soft-delete, so update
            }
        }

        // 5. Execute operations
        if (toAdd.Any())
        {
            GenericReturnDTO addResult = _unitOfWork.CompanyJobListingRepository.AddRange(toAdd);
        }

        if (toUpdate.Any())
        {
            GenericReturnDTO updateResult = _unitOfWork.CompanyJobListingRepository.UpdateRange(toUpdate);
        }

        result.Success = true;
        result.Message = "Job Profiles updated successfully";
        return result;
    }

    public OperationStatusViewModel AddJobListings(List<CompanyJobListingDTO> jobListings)
    {
        OperationStatusViewModel result = new();
        if (jobListings == null || jobListings.First().CompanyId <= 0)
        {
            result.Message = "No Job Profiles to be added";
            return result;
        }

        List<CompanyJobListing> companyJobListings = jobListings.Select(jl => new CompanyJobListing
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

        GenericReturnDTO operationResult = _unitOfWork.CompanyJobListingRepository.AddRange(companyJobListings);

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


        CompanyProfile? existingCompanyProfile = _unitOfWork.CompanyProfileRepository.GetFirstOrDefault(c => c.IsDeleted == false && c.Id == companyId);

        if (existingCompanyProfile == null)
        {
            result.Message = "Company does not exist.";
            return new CompanyProfileDTO();
        }

        CompanyProfileDTO companyData = new()
        {
            CompanyId = existingCompanyProfile.Id,
            CompanyWebsite = existingCompanyProfile.CompanyWebsite,
            Location = existingCompanyProfile.Location,
            Description = existingCompanyProfile.Description,
            Name = existingCompanyProfile.Name
        };

        return companyData;
    }

    public List<CompanyJobListingDTO> GetCompanyJobListings(int companyId)
    {
        List<CompanyJobListing> jobListings = _unitOfWork.CompanyJobListingRepository.GetList(jl => jl.CompanyId == companyId && jl.IsDeleted == false);

        List<CompanyJobListingDTO> jobListingsDTO = jobListings.Select(jl => new CompanyJobListingDTO
        {
            ApplicationEndDate = jl.ApplicationEndDate,
            ApplicationStartDate = jl.ApplicationStartDate,
            CompanyId = jl.CompanyId,
            JobDomain = jl.JobDomain!,
            JobProfie = jl.JobProfile!,
            MaxBacklogsAllowed = jl.MaxBacklogsAllowed,
            MaximumSalary = jl.MaximumSalary,
            MinCgpaRequired = jl.MinCgpaRequired,
            MinimumSalary = jl.MinimumSalary,
            SalaryUnit = jl.SalaryUnit,
            UniqueGeneratedKey = jl.GeneratedKey!
        }).ToList();

        return jobListingsDTO;
    }


}
