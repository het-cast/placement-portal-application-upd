using System.Linq.Expressions;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;
using LinqKit;
using PlacementPortal.BLL.Constants;
using PlacementPortal.BLL.Helper;
using Hangfire;

namespace PlacementPortal.BLL.Service;

public class CompanyService : ICompanyService
{
    private readonly IUnitOfWork _unitOfWork;

    private readonly ProtectorHelper _protector;

    private readonly IGlobalService _globalService;
    private readonly EmailHelper _emailHelper;


    public CompanyService(IUnitOfWork unitOfWork, ProtectorHelper protector, IGlobalService globalService, EmailHelper emailHelper)
    {
        _unitOfWork = unitOfWork;
        _protector = protector;
        _globalService = globalService;
        _emailHelper = emailHelper;
    }

    public async Task<PaginationDTO<CompanyJobListingDTO>> GetCompanyJobListingsPaginated(int companyId, PaginationRequestDTO paginationRequest, JobFiltersDTO jobFilters)
    {
        Expression<Func<CompanyJobListing, bool>> expression = PredicateBuilder.New<CompanyJobListing>();

        expression = j => j.IsDeleted == false && j.CompanyId == companyId;
        if (!string.IsNullOrEmpty(paginationRequest.SearchFilter))
        {
            string keyword = paginationRequest.SearchFilter.ToLower();
            expression = expression.And(j => j.Company.Name.ToLower().Contains(keyword) ||
                j.Company.Location!.ToLower().Contains(keyword));
        }


        if (!string.IsNullOrEmpty(jobFilters.JobDomain))
            expression = expression.And(j => j.JobDomain == jobFilters.JobDomain);
        if (jobFilters.MinCgpaRequired > 0)
            expression = expression.And(j => j.CompanyVisit.MinCgpaRequired >= jobFilters.MinCgpaRequired);
        if (jobFilters.MaxBacklogsAllowed >= 0)
            expression = expression.And(j => j.CompanyVisit.MaxBacklogsAllowed <= jobFilters.MaxBacklogsAllowed);
        if (jobFilters.MinPackage > 0)
            expression = expression.And(j => j.MinimumSalary >= jobFilters.MinPackage);
        if (jobFilters.MaxPackage > 0)
            expression = expression.And(j => j.MaximumSalary <= jobFilters.MaxPackage);
        if (jobFilters.StudentBacklog >= 0)
        {
            expression = expression.And(j => j.CompanyVisit.MaxBacklogsAllowed >= jobFilters.StudentBacklog);
        }
        if (jobFilters.StudentCGPA >= 0)
        {
            expression = expression.And(j => jobFilters.StudentCGPA >= j.CompanyVisit.MinCgpaRequired);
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
                                                                ApplicationEndDate = j.CompanyVisit.ApplicationEndDate,
                                                                ApplicationStartDate = j.CompanyVisit.ApplicationStartDate,
                                                                CompanyId = j.CompanyId,
                                                                UniqueGeneratedKey = j.GeneratedKey ?? "",
                                                                JobListingId = j.Id,
                                                                JobDomain = j.JobDomain ?? "",
                                                                JobProfie = j.JobProfile ?? "",
                                                                SalaryUnit = j.SalaryUnit,
                                                                MaxBacklogsAllowed = j.CompanyVisit.MaxBacklogsAllowed,
                                                                MinCgpaRequired = j.CompanyVisit.MinCgpaRequired,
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
            expression = expression.And(c => c.CompanyJobListings != null && c.CompanyJobListings.Any(j => j.CompanyVisit.MinCgpaRequired >= jobFilters.MinCgpaRequired));
        if (jobFilters.MaxBacklogsAllowed >= 0)
            expression = expression.And(c => c.CompanyJobListings != null && c.CompanyJobListings.Any(j => j.CompanyVisit.MaxBacklogsAllowed <= jobFilters.MaxBacklogsAllowed));
        if (jobFilters.MinPackage > 0)
            expression = expression.And(c => c.CompanyJobListings != null && c.CompanyJobListings.Any(j => j.MinimumSalary >= jobFilters.MinPackage));
        if (jobFilters.MaxPackage > 0)
            expression = expression.And(c => c.CompanyJobListings != null && c.CompanyJobListings.Any(j => j.MaximumSalary <= jobFilters.MaxPackage));
        if (jobFilters.StudentBacklog >= 0)
        {
            expression = expression.And(c => c.CompanyJobListings != null && c.CompanyJobListings.Any(j => j.CompanyVisit.MaxBacklogsAllowed >= jobFilters.StudentBacklog));
        }
        if (jobFilters.StudentCGPA >= 0)
        {
            expression = expression.And(c => c.CompanyJobListings != null && c.CompanyJobListings.Any(j => jobFilters.StudentCGPA >= j.CompanyVisit.MinCgpaRequired));
        }

        Expression<Func<CompanyProfile, object>> orderBy = c => c.Id;

        if (!string.IsNullOrEmpty(paginationRequest.SortColumn) && !string.IsNullOrEmpty(paginationRequest.SortOrder))
        {
            orderBy = paginationRequest.SortColumn switch
            {
                "Id" => c => c.Id,
                "CreatedAt" => c => c.CreatedAt,
                _ => c => c.Id,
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

            CompanyProfile? existingCompany = await _unitOfWork.CompanyProfileRepository
                .GetFirstOrDefault(c => c.Name.ToLower().Trim() == companyProfile.Name.ToLower().Trim())!;

            if (existingCompany != null)
            {
                result.Message = Consts.ExistsMessage(Consts.EntityConst.CompanyProfile);
                return result;
            }

            CompanyProfile company = new()
            {
                Name = companyProfile.Name,
                CompanyWebsite = companyProfile.CompanyWebsite,
                Description = companyProfile.Description,
                Location = companyProfile.Location,
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
                CreatedBy = _globalService.RoleIdOfLoggedInUser(),
                ModifiedBy = _globalService.RoleIdOfLoggedInUser()
            };

            await _unitOfWork.CompanyProfileRepository.Add(company);
            await _unitOfWork.SaveChangesAsync();
            string protectedId = _protector.ProtectId(company.Id);

            var testEmail = "het.pandya2110@yopmail.com";
            await _emailHelper.SendEmailAsync(testEmail, "subject", "body");
            BackgroundJob.Enqueue(() => _emailHelper.SendEmailSync(testEmail, "subject", "body"));


            result.Success = true;
            result.Message = Consts.AddedMessage(Consts.EntityConst.CompanyProfile);
            result.Data = protectedId;
            result.Id = company.Id;

            return result;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<OperationStatusViewModel> UpdateCompanyProfile(CompanyProfileDTO companyProfile, int companyId)
    {

        OperationStatusViewModel result = new();
        companyProfile.CompanyId = companyId;
        CompanyProfile? existingCompany = await _unitOfWork.CompanyProfileRepository
                                                           .GetFirstOrDefault(c => (c.Name.ToLower().Trim() == companyProfile.Name.ToLower().Trim() ||
                                                                                    c.CompanyWebsite!.ToLower().Trim() == companyProfile.CompanyWebsite!.ToLower().Trim()) && c.Id != companyId)!;

        if (existingCompany != null)
        {
            result.Message = Consts.ExistsMessage(Consts.EntityConst.CompanyProfile);
            return result;
        }

        CompanyProfile? targetedCompany = await _unitOfWork.CompanyProfileRepository
                                                           .GetFirstOrDefault(c => c.Id == companyId)!;

        if (targetedCompany != null)
        {
            targetedCompany.CompanyWebsite = companyProfile.CompanyWebsite;
            targetedCompany.Name = companyProfile.Name;
            targetedCompany.Location = companyProfile.Location;
            targetedCompany.Description = companyProfile.Description;
            targetedCompany.ModifiedAt = DateTime.Now;
            targetedCompany.ModifiedBy = _globalService.RoleIdOfLoggedInUser();
        }

        GenericReturnDTO operationResult = _unitOfWork.CompanyProfileRepository.Update(targetedCompany);
        await _unitOfWork.SaveChangesAsync();

        result.Success = operationResult.Success;
        if (result.Success)
        {
            result.Message = Consts.ExistsMessage(Consts.EntityConst.CompanyProfile);
            return result;
        }
        result.Message = Consts.UpdatedFailedMessage(Consts.EntityConst.CompanyProfile);
        return result;
    }

    public async Task<OperationStatusViewModel> UpdateJobListings(JobListingOperationDTO jobListingData)
    {


        OperationStatusViewModel result = new();
        try
        {
            if (jobListingData.JobListingCommon == null || jobListingData.JobListingCommon.CompanyId == null)
            {
                result.Message = Consts.CompanyConst.CompanyNotFound;
                return result;
            }

            int companyId = _protector.UnProtectId(jobListingData.JobListingCommon.CompanyId);

            if (jobListingData.JobListings == null || !jobListingData.JobListings.Any() || companyId <= 0)
            {
                result.Message = Consts.CompanyConst.NoListingsFoundToUpdate;
                return result;
            }

            List<CompanyJobListing> existingListings = await _unitOfWork.CompanyJobListingRepository
                                            .GetListInclude(x => x.CompanyId == companyId && x.IsDeleted == false, x => x.CompanyVisit);
            CompanyVisit exisingCompanyVisit = await _unitOfWork.CompanyVisitRepository.GetFirstOrDefault(cv => cv.CompanyId == companyId)!;

            var existingMap = existingListings.ToDictionary(x => $"{x.JobProfile?.ToLower()}-{x.JobDomain?.ToLower()}");
            var incomingMap = jobListingData.JobListings.ToDictionary(x => $"{x.JobProfie!.ToLower()}-{x.JobDomain!.ToLower()}");

            List<CompanyJobListing> toAdd = new();
            List<CompanyJobListing> toUpdate = new();
            List<CompanyJobListing> toDelete = new();

            foreach (var dto in jobListingData.JobListings)
            {
                // var key = $"{dto.JobProfie.ToLower()}-{dto.JobDomain.ToLower()}";
                string key = dto.UniqueGeneratedKey!;

                if (existingMap.ContainsKey(key))
                {
                    // Update existing
                    CompanyJobListing entity = existingMap[key];
                    entity.CompanyVisit.ApplicationStartDate = jobListingData.JobListingCommon.ApplicationStartDate;
                    entity.CompanyVisit.ModifiedBy = _globalService.RoleIdOfLoggedInUser();
                    entity.CompanyVisit.ModifiedAt = DateTime.Now;
                    entity.CompanyVisit.ApplicationEndDate = jobListingData.JobListingCommon.ApplicationEndDate;
                    entity.CompanyVisit.MinCgpaRequired = jobListingData.JobListingCommon.MinCgpaRequired;
                    entity.CompanyVisit.MaxBacklogsAllowed = jobListingData.JobListingCommon.MaxBacklogsAllowed;
                    entity.MinimumSalary = dto.MinimumSalary;
                    entity.MaximumSalary = dto.MaximumSalary;
                    entity.SalaryUnit = jobListingData.JobListingCommon.SalaryUnit;
                    entity.ModifiedAt = DateTime.Now;
                    entity.ModifiedBy = _globalService.RoleIdOfLoggedInUser();
                    toUpdate.Add(entity);
                }
                else
                {
                    // Add new
                    CompanyJobListing newEntity = new()
                    {
                        CompanyId = companyId,
                        JobDomain = dto.JobDomain,
                        JobProfile = dto.JobProfie,
                        MinimumSalary = dto.MinimumSalary,
                        MaximumSalary = dto.MaximumSalary,
                        SalaryUnit = jobListingData.JobListingCommon.SalaryUnit,
                        IsDeleted = false,
                        CreatedBy = _globalService.RoleIdOfLoggedInUser(),
                        ModifiedBy = _globalService.RoleIdOfLoggedInUser(),
                        CompanyVisitId = exisingCompanyVisit.Id
                    };
                    toAdd.Add(newEntity);
                }
            }

            // Find and mark deletions
            foreach (var key in existingMap.Keys)
            {
                if (!incomingMap.ContainsKey(key))
                {
                    CompanyJobListing entity = existingMap[key];
                    entity.IsDeleted = true;
                    toUpdate.Add(entity); //Soft deleting so update
                }
            }

            if (exisingCompanyVisit == null)
            {
                CompanyVisit companyVisit = new()
                {
                    ApplicationEndDate = jobListingData.JobListingCommon.ApplicationEndDate,
                    ApplicationStartDate = jobListingData.JobListingCommon.ApplicationStartDate,
                    CompanyId = companyId,
                    MaxBacklogsAllowed = jobListingData.JobListingCommon.MaxBacklogsAllowed,
                    MinCgpaRequired = jobListingData.JobListingCommon.MinCgpaRequired,
                    ModifiedBy = _globalService.RoleIdOfLoggedInUser(),
                    CreatedBy = _globalService.RoleIdOfLoggedInUser(),
                    ModifiedAt = DateTime.Now,
                    CreatedAt = DateTime.Now
                };

                GenericReturnDTO companyVisitResult = await _unitOfWork.CompanyVisitRepository.Add(companyVisit);
                foreach (var jobListing in toAdd)
                {
                    jobListing.CompanyVisit = companyVisit;
                }
            }


            // Execute operations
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
            result.Message = Consts.CompanyConst.JobListingSavedSuccessfully;

        }
        catch (Exception)
        {
            result.Message = Consts.CompanyConst.JobListingFailedToSave;
        }
        return result;
    }

    public async Task<CompanyProfileDTO> GetCompanyDetailById(int companyId)
    {

        if (companyId == 0)
        {
            return new CompanyProfileDTO();
        }
        CompanyProfile? existingCompanyProfile = await _unitOfWork.CompanyProfileRepository.GetFirstOrDefault(c => c.IsDeleted == false && c.Id == companyId)!;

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

    public async Task<List<CompanyJobListingDTO>> GetCompanyJobListings(string companyId)
    {
        try
        {
            int companyIdInt = _protector.UnProtectId(companyId);

            List<CompanyJobListing> jobListings = await _unitOfWork.CompanyJobListingRepository.GetListInclude(jl => jl.CompanyId == companyIdInt && jl.IsDeleted == false, jl => jl.CompanyVisit);

            List<CompanyJobListingDTO> jobListingsDTO = jobListings.Select(jl => new CompanyJobListingDTO
            {
                ApplicationEndDate = jl.CompanyVisit.ApplicationEndDate,
                ApplicationStartDate = jl.CompanyVisit.ApplicationStartDate,
                CompanyId = jl.CompanyId,
                JobDomain = jl.JobDomain!,
                JobProfie = jl.JobProfile!,
                MaxBacklogsAllowed = jl.CompanyVisit.MaxBacklogsAllowed,
                MaximumSalary = jl.MaximumSalary,
                MinCgpaRequired = jl.CompanyVisit.MinCgpaRequired,
                MinimumSalary = jl.MinimumSalary,
                SalaryUnit = jl.SalaryUnit,
                UniqueGeneratedKey = jl.GeneratedKey!
            }).ToList();

            return jobListingsDTO;
        }
        catch (Exception ex)
        {
            return new List<CompanyJobListingDTO>();
        }
    }

    public string ProtectId(int id)
    {
        string protectedId = _protector.ProtectId(id);

        return protectedId;
    }

    public int UnProtectId(string id)
    {
        int idInt = _protector.UnProtectId(id);

        return idInt;
    }

}
