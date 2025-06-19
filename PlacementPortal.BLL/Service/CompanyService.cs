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
using Microsoft.AspNetCore.DataProtection;
using PlacementPortal.BLL.Constants;

namespace PlacementPortal.BLL.Service;

public class CompanyService : ICompanyService
{
    private readonly IUnitOfWork _unitOfWork;

    private readonly IDataProtector _protector;

    public CompanyService(IUnitOfWork unitOfWork, IDataProtectionProvider dataProtectionProvider)
    {
        _unitOfWork = unitOfWork;
        _protector = dataProtectionProvider.CreateProtector("CompanyIdProtector");
    }

    public async Task<PaginationDTO<CompanyJobListingDTO>> GetCompanyJobListingsPaginated(int companyId, PaginationRequestDTO paginationRequest, JobFiltersDTO jobFilters)
    {
        Expression<Func<CompanyJobListing, bool>> expression = PredicateBuilder.New<CompanyJobListing>();

        expression = j => j.IsDeleted == false && j.CompanyId == companyId;
        if (!string.IsNullOrEmpty(paginationRequest.SearchFilter))
        {
            string keyword = paginationRequest.SearchFilter.ToLower();
            expression = expression.And(j => j.Company.Name.ToLower().Contains(keyword) ||
                j.Company.Location.ToLower().Contains(keyword));
        }

        if (!string.IsNullOrEmpty(jobFilters.JobDomain))
            expression = expression.And(j => j.JobDomain == jobFilters.JobDomain);
        if (jobFilters.MinCgpaRequired > 0)
            expression = expression.And(j => j.MinCgpaRequired >= jobFilters.MinCgpaRequired);
        if (jobFilters.MaxBacklogsAllowed >= 0)
            expression = expression.And(j => j.MaxBacklogsAllowed <= jobFilters.MaxBacklogsAllowed);
        if (jobFilters.MinPackage > 0)
            expression = expression.And(j => j.MinimumSalary >= jobFilters.MinPackage);
        if (jobFilters.MaxPackage > 0)
            expression = expression.And(j => j.MaximumSalary <= jobFilters.MaxPackage);
        if (jobFilters.StudentBacklog >= 0)
        {
            expression = expression.And(j => j.MaxBacklogsAllowed >= jobFilters.StudentBacklog);
        }
        if (jobFilters.StudentCGPA >= 0)
        {
            expression = expression.And(j => jobFilters.StudentCGPA >= j.MinCgpaRequired);
        }

        Expression<Func<CompanyJobListing, object>> orderBy = j => j.Id;

        if (!string.IsNullOrEmpty(paginationRequest.SortColumn) && !string.IsNullOrEmpty(paginationRequest.SortOrder))
        {
            orderBy = paginationRequest.SortColumn switch
            {
                "Id" => c => c.Id,
                "CreatedAt" => c => c.CreatedAt,
                _ => c => c.Company.CreatedAt,
            };
        }

        bool isAscending = paginationRequest.SortOrder == FilterConst.Ascending;

        Expression<Func<CompanyJobListing, object>> orderThenBy = j => j.Id;

        (int totalCount, List<CompanyJobListingDTO> companyJobListings) = await _unitOfWork.CompanyJobListingRepository.GetListPaginated(
                                                            expression,
                                                            j => new CompanyJobListingDTO
                                                            {
                                                                ApplicationEndDate = j.ApplicationEndDate,
                                                                ApplicationStartDate = j.ApplicationStartDate,
                                                                CompanyId = j.CompanyId,
                                                                UniqueGeneratedKey = j.GeneratedKey,
                                                                JobListingId = j.Id,
                                                                JobDomain = j.JobDomain,
                                                                JobProfie = j.JobProfile,
                                                                SalaryUnit = j.SalaryUnit,
                                                                MaxBacklogsAllowed = j.MaxBacklogsAllowed,
                                                                MinCgpaRequired = j.MinCgpaRequired,
                                                                MaximumSalary = j.MaximumSalary,
                                                                MinimumSalary = j.MaximumSalary,
                                                            },
                                                            orderBy,
                                                            orderThenBy,
                                                            isAscending,
                                                            paginationRequest.CurrentPage,
                                                            paginationRequest.PageSize
                                                        );

        return new PaginationDTO<CompanyJobListingDTO>
        {
            Items = companyJobListings,
            TotalPages = (int)Math.Ceiling((double)totalCount / paginationRequest.PageSize),
            TotalRecords = totalCount,
            PageSize = paginationRequest.PageSize,
            CurrentPage = paginationRequest.CurrentPage,
            StartIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + 1,
            EndIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + companyJobListings.Count
        };

    }

    // public async Task<PaginationDTO<CompanyJobListingDTO>> GetCompanyJobListingsPaginated(PaginationRequestDTO paginationRequest, JobFiltersDTO jobFilters)
    // {
    //     (int totalCount, List<CompanyJobListing> jobListings) = await _unitOfWork.CompanyJobListingRepository
    //         .GetFilteredJobListings(companyId, currentPage, pageSize, searchFilter, sortColumn, sortOrder, jobFilters);

    //     List<CompanyJobListingDTO> jobListingsDTO = jobListings.Select(x => new CompanyJobListingDTO
    //     {
    //         JobListingId = x.Id,
    //         CompanyId = x.CompanyId,
    //         UniqueGeneratedKey = x.GeneratedKey,
    //         JobDomain = x.JobDomain,
    //         JobProfie = x.JobProfile,
    //         ApplicationStartDate = x.ApplicationStartDate,
    //         ApplicationEndDate = x.ApplicationEndDate,
    //         MinCgpaRequired = x.MinCgpaRequired ?? 0,
    //         MaxBacklogsAllowed = x.MaxBacklogsAllowed ?? 0,
    //         MinimumSalary = x.MinimumSalary ?? 0,
    //         MaximumSalary = x.MaximumSalary ?? 0,
    //         SalaryUnit = x.SalaryUnit
    //     }).ToList();

    //     return new PaginationDTO<CompanyJobListingDTO>
    //     {
    //         Items = jobListingsDTO,
    //         TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
    //         TotalRecords = totalCount,
    //         PageSize = pageSize,
    //         CurrentPage = currentPage,
    //         StartIndex = (currentPage - 1) * pageSize + 1,
    //         EndIndex = (currentPage - 1) * pageSize + jobListings.Count
    //     };
    // }



    // public PaginationDTO<CompanyJobListingDTO> GetJobListingsPaginated(int companyId, PaginationRequestDTO paginationRequest)
    // {

    //     Expression<Func<CompanyJobListing, bool>> expression = jl => jl.CompanyId == companyId && jl.IsDeleted == true;

    //     (int totalCount, List<CompanyJobListingDTO> jobListingsPaginated) = _unitOfWork.CompanyJobListingRepository.GetListPaginated(
    //         expression,
    //         x => new CompanyJobListingDTO()
    //         {
    //             JobListingId = x.Id,
    //             CompanyId = x.CompanyId,
    //             UniqueGeneratedKey = x.GeneratedKey,
    //             JobDomain = x.JobDomain,
    //             JobProfie = x.JobProfile,
    //             ApplicationStartDate = x.ApplicationStartDate,
    //             ApplicationEndDate = x.ApplicationEndDate,
    //             MinCgpaRequired = x.MinCgpaRequired ?? 0,
    //             MaxBacklogsAllowed = x.MaxBacklogsAllowed ?? 0,
    //             MinimumSalary = x.MinimumSalary ?? 0,
    //             MaximumSalary = x.MaximumSalary ?? 0,
    //             SalaryUnit = x.SalaryUnit
    //         },
    //         jl => jl.Id,
    //         jl => jl.JobProfile,
    //         true,
    //         paginationRequest.CurrentPage,
    //         paginationRequest.PageSize
    //     );

    //     return new PaginationDTO<CompanyJobListingDTO>
    //     {
    //         StartIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + 1,
    //         EndIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + jobListingsPaginated.Count,
    //         CurrentPage = paginationRequest.CurrentPage,
    //         TotalPages = (int)Math.Ceiling((double)totalCount / paginationRequest.PageSize),
    //         Items = jobListingsPaginated,
    //         TotalRecords = totalCount
    //     };
    // }

    // public async Task<PaginationDTO<CompanyProfileDTO>> GetCompanyProfilesPaginated(int currentPage, int pageSize, string searchFilter, string sortColumn, string sortOrder, JobFiltersDTO jobFilters)
    // {

    //     (int totalCount, List<CompanyProfile> companies) = await _unitOfWork.CompanyProfileRepository
    //                                              .GetFilteredCompanyProfiles(currentPage, pageSize, searchFilter, sortColumn, sortOrder, jobFilters);

    //     List<CompanyProfileDTO> companiesDTO = companies.Select(c => new CompanyProfileDTO
    //     {
    //         CompanyId = c.Id,
    //         Name = c.Name,
    //         CompanyWebsite = c.CompanyWebsite,
    //         Description = c.Description,
    //         Location = c.Location
    //     }).ToList();

    //     return new PaginationDTO<CompanyProfileDTO>
    //     {
    //         Items = companiesDTO,
    //         TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
    //         TotalRecords = totalCount,
    //         PageSize = pageSize,
    //         CurrentPage = currentPage,
    //         StartIndex = (currentPage - 1) * pageSize + 1,
    //         EndIndex = (currentPage - 1) * pageSize + companiesDTO.Count
    //     };
    // }

    public async Task<PaginationDTO<CompanyProfileDTO>> GetCompanyProfilesPaginated(PaginationRequestDTO paginationRequest, JobFiltersDTO jobFilters)
    {
        Expression<Func<CompanyProfile, bool>> expression = PredicateBuilder.New<CompanyProfile>();

        expression = c => c.IsDeleted == false;
        if (!string.IsNullOrEmpty(paginationRequest.SearchFilter))
        {
            string keyword = paginationRequest.SearchFilter.ToLower();
            expression = expression.And(c => c.Name.ToLower().Contains(keyword) ||
                c.Location.ToLower().Contains(keyword));
        }

        if (!string.IsNullOrEmpty(jobFilters.JobDomain))
            expression = expression.And(c => c.CompanyJobListings != null && c.CompanyJobListings.Any(j => j.JobDomain == jobFilters.JobDomain));
        if (jobFilters.MinCgpaRequired > 0)
            expression = expression.And(c => c.CompanyJobListings != null && c.CompanyJobListings.Any(j => j.MinCgpaRequired >= jobFilters.MinCgpaRequired));
        if (jobFilters.MaxBacklogsAllowed >= 0)
            expression = expression.And(c => c.CompanyJobListings != null && c.CompanyJobListings.Any(j => j.MaxBacklogsAllowed <= jobFilters.MaxBacklogsAllowed));
        if (jobFilters.MinPackage > 0)
            expression = expression.And(c => c.CompanyJobListings != null && c.CompanyJobListings.Any(j => j.MinimumSalary >= jobFilters.MinPackage));
        if (jobFilters.MaxPackage > 0)
            expression = expression.And(c => c.CompanyJobListings != null && c.CompanyJobListings.Any(j => j.MaximumSalary <= jobFilters.MaxPackage));
        if (jobFilters.StudentBacklog >= 0)
        {
            expression = expression.And(c => c.CompanyJobListings != null && c.CompanyJobListings.Any(j => j.MaxBacklogsAllowed >= jobFilters.StudentBacklog));
        }
        if (jobFilters.StudentCGPA >= 0)
        {
            expression = expression.And(c => c.CompanyJobListings != null && c.CompanyJobListings.Any(j => jobFilters.StudentCGPA >= j.MinCgpaRequired));
        }

        Expression<Func<CompanyProfile, object>> orderBy = c => c.Id;

        if (!string.IsNullOrEmpty(paginationRequest.SortColumn) && !string.IsNullOrEmpty(paginationRequest.SortOrder))
        {
            orderBy = paginationRequest.SortColumn switch
            {
                "Id" => c => c.Id,
                "CreatedAt" => c => c.CreatedAt,
                _ => c => c.Location,
            };
        }

        bool isAscending = paginationRequest.SortOrder == FilterConst.Ascending;

        Expression<Func<CompanyProfile, object>> orderThenBy = c => c.Id;

        (int totalCount, List<CompanyProfileDTO> companyProfiles) = await _unitOfWork.CompanyProfileRepository.GetListPaginated(
                                                            expression,
                                                            c => new CompanyProfileDTO
                                                            {
                                                                CompanyId = c.Id,
                                                                CompanyWebsite = c.CompanyWebsite,
                                                                Description = c.Description,
                                                                Location = c.Location,
                                                                Name = c.Name
                                                            },
                                                            orderBy,
                                                            orderThenBy,
                                                            isAscending,
                                                            paginationRequest.CurrentPage,
                                                            paginationRequest.PageSize
                                                        );

        return new PaginationDTO<CompanyProfileDTO>
        {
            Items = companyProfiles,
            TotalPages = (int)Math.Ceiling((double)totalCount / paginationRequest.PageSize),
            TotalRecords = totalCount,
            PageSize = paginationRequest.PageSize,
            CurrentPage = paginationRequest.CurrentPage,
            StartIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + 1,
            EndIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + companyProfiles.Count
        };

    }

    public async Task<GenericReturnDTO> AddCompanyProfile(CompanyProfileDTO companyProfile)
    {
        try
        {
            GenericReturnDTO result = new()
            {
                Success = false
            };

            // Check if company already exists
            CompanyProfile? existingCompany = await _unitOfWork.CompanyProfileRepository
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

            await _unitOfWork.CompanyProfileRepository.Add(company);
            await _unitOfWork.SaveChangesAsync();

            result.Success = true;
            result.Message = "Company profile added successfully";
            result.Data = company.Id;
            result.Id = company.Id;

            return result;
        }
        catch (Exception Ex)
        {
            throw;
        }


    }

    public async Task<OperationStatusViewModel> UpdateCompanyProfile(CompanyProfileDTO companyProfile, int companyId)
    {

        OperationStatusViewModel result = new OperationStatusViewModel();
        companyProfile.CompanyId = companyId;
        CompanyProfile? existingCompany = await _unitOfWork.CompanyProfileRepository
                                                           .GetFirstOrDefault(c => (c.Name.ToLower().Trim() == companyProfile.Name.ToLower().Trim() ||
                                                                                    c.CompanyWebsite!.ToLower().Trim() == companyProfile.CompanyWebsite!.ToLower().Trim()) && c.Id != companyId)!;

        if (existingCompany != null)
        {
            result.Message = "Company Already exists with this details";
            return result;
        }

        CompanyProfile? targetedCompany = await _unitOfWork.CompanyProfileRepository
                                         .GetFirstOrDefault(c => c.Id == companyId);

        if (targetedCompany != null)
        {
            targetedCompany.CompanyWebsite = companyProfile.CompanyWebsite;
            targetedCompany.Name = companyProfile.Name;
            targetedCompany.Location = companyProfile.Location;
            targetedCompany.Description = companyProfile.Description;
        }

        GenericReturnDTO operationResult = _unitOfWork.CompanyProfileRepository.Update(targetedCompany);
        await _unitOfWork.SaveChangesAsync();

        result.Success = operationResult.Success;
        if (result.Success)
        {
            result.Message = "Company Profile Updated Successfully";
            return result;
        }

        result.Message = "Company Profile not updated successfully";
        return result;
    }

    public async Task<OperationStatusViewModel> UpdateJobListings(JobListingOperationDTO jobListingData)
    {


        OperationStatusViewModel result = new();
        try
        {
            string decryptedCompanyId = _protector.Unprotect(jobListingData.JobListingCommon.CompanyId);
            int companyId = int.Parse(decryptedCompanyId);

            if (jobListingData.JobListings == null || !jobListingData.JobListings.Any() || companyId <= 0)
            {
                result.Message = "No Job Profiles to be updated";
                return result;
            }

            List<CompanyJobListing> existingListings = await _unitOfWork.CompanyJobListingRepository
                                              .GetList(x => x.CompanyId == companyId && x.IsDeleted == false);

            // Prepare mappings of existing and incoming
            var existingMap = existingListings.ToDictionary(x => $"{x.JobProfile?.ToLower()}-{x.JobDomain?.ToLower()}");
            var incomingMap = jobListingData.JobListings.ToDictionary(x => $"{x.JobProfie.ToLower()}-{x.JobDomain.ToLower()}");

            List<CompanyJobListing> toAdd = new();
            List<CompanyJobListing> toUpdate = new();
            List<CompanyJobListing> toDelete = new();

            foreach (var dto in jobListingData.JobListings)
            {
                // var key = $"{dto.JobProfie.ToLower()}-{dto.JobDomain.ToLower()}";
                string key = dto.UniqueGeneratedKey;

                if (existingMap.ContainsKey(key))
                {
                    // Update existing
                    CompanyJobListing entity = existingMap[key];
                    entity.ApplicationStartDate = jobListingData.JobListingCommon.ApplicationStartDate;
                    entity.ApplicationEndDate = jobListingData.JobListingCommon.ApplicationEndDate;
                    entity.MinCgpaRequired = jobListingData.JobListingCommon.MinCgpaRequired;
                    entity.MaxBacklogsAllowed = jobListingData.JobListingCommon.MaxBacklogsAllowed;
                    entity.MinimumSalary = dto.MinimumSalary;
                    entity.MaximumSalary = dto.MaximumSalary;
                    entity.SalaryUnit = jobListingData.JobListingCommon.SalaryUnit;
                    toUpdate.Add(entity);
                }
                else
                {
                    // Add new
                    CompanyJobListing newEntity = new()
                    {
                        CompanyId = companyId,
                        ApplicationStartDate = jobListingData.JobListingCommon.ApplicationStartDate,
                        ApplicationEndDate = jobListingData.JobListingCommon.ApplicationEndDate,
                        MinCgpaRequired = jobListingData.JobListingCommon.MinCgpaRequired,
                        MaxBacklogsAllowed = jobListingData.JobListingCommon.MaxBacklogsAllowed,
                        JobDomain = dto.JobDomain,
                        JobProfile = dto.JobProfie,
                        MinimumSalary = dto.MinimumSalary,
                        MaximumSalary = dto.MaximumSalary,
                        SalaryUnit = jobListingData.JobListingCommon.SalaryUnit,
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
                    toUpdate.Add(entity); //Soft deleting so update
                }
            }

            // 5. Execute operations
            if (toAdd.Any())
            {
                GenericReturnDTO addResult = await _unitOfWork.CompanyJobListingRepository.AddRange(toAdd);
            }

            if (toUpdate.Any())
            {
                GenericReturnDTO updateResult = _unitOfWork.CompanyJobListingRepository.UpdateRange(toUpdate);
            }
            await _unitOfWork.SaveChangesAsync();

            result.Success = true;
            result.Message = "Job Profiles updated successfully";

        }
        catch (Exception Ex)
        {
            result.Message = "Not updated Successfully";
        }
        return result;
    }

    public async Task<OperationStatusViewModel> AddJobListings(List<CompanyJobListingDTO> jobListings)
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

        GenericReturnDTO operationResult = await _unitOfWork.CompanyJobListingRepository.AddRange(companyJobListings);
        await _unitOfWork.SaveChangesAsync();
        if (operationResult.Success)
        {
            result.Success = true;
            result.Message = "Job Profiles added Successfully";
            return result;
        }

        result.Message = "Job Profiles not added successfully";
        return result;
    }

    public async Task<CompanyProfileDTO> GetCompanyDetailById(int companyId)
    {

        if (companyId == 0)
        {
            return new CompanyProfileDTO();
        }
        CompanyProfile? existingCompanyProfile = await _unitOfWork.CompanyProfileRepository.GetFirstOrDefault(c => c.IsDeleted == false && c.Id == companyId);

        if (existingCompanyProfile == null)
        {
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

    public async Task<List<CompanyJobListingDTO>> GetCompanyJobListings(int companyId)
    {
        List<CompanyJobListing> jobListings = await _unitOfWork.CompanyJobListingRepository.GetList(jl => jl.CompanyId == companyId && jl.IsDeleted == false);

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
