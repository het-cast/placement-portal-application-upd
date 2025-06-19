using System.Linq.Expressions;
using PlacementPortal.BLL.Constants;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Service;

public class ResumeService : IResumeService
{
    private readonly IUnitOfWork _unitOfWork;

    private readonly IGlobalService _globalService;

    public ResumeService(IUnitOfWork unitOfWork, IGlobalService globalService)
    {
        _unitOfWork = unitOfWork;
        _globalService = globalService;
    }


    public async Task<ResumeUploadDTO> GetResumeForStudent()
    {


        TokenDataDTO tokenData = _globalService.GetTokenData();
        Resume? resumeDetails = await _unitOfWork.ResumeRepository.GetFirstOrDefault(r => r.Student.Email == tokenData.Email);

        if (resumeDetails == null)
        {
            return new ResumeUploadDTO();
        }

        ResumeUploadDTO resumeUpload = new()
        {
            OriginalFileName = resumeDetails.ResumeName,
            ResumePath = resumeDetails.ResumeFileUrl,
            ResumeId = resumeDetails.Id,
        };

        return resumeUpload;
    }

    public async Task<PaginationDTO<ResumeUploadDTO>> GetResumesPaginated(PaginationRequestDTO paginationRequest)
    {
        Expression<Func<Resume, bool>> expression;

        if (string.IsNullOrWhiteSpace(paginationRequest.SearchFilter))
        {
            expression = r => true;
        }
        else
        {
            string lowerSearch = paginationRequest.SearchFilter.ToLower().Trim();
            expression = r =>
                r.Student.Email.ToLower().Trim().Contains(lowerSearch) ||
                r.Student.UserDetails.Any(ud =>
                    ud.FirstName.ToLower().Trim().Contains(lowerSearch) ||
                    ud.MiddleName.ToLower().Trim().Contains(lowerSearch) ||
                    ud.LastName.ToLower().Trim().Contains(lowerSearch)) ||
                r.ResumeName.ToLower().Trim().Contains(lowerSearch);
        }

        bool isAscending = paginationRequest.SortOrder.Equals(FilterConst.Ascending);

        Expression<Func<Resume, object>> orderBy = r => r.Id;

        if (!string.IsNullOrEmpty(paginationRequest.SortColumn))
        {
            orderBy = paginationRequest.SortColumn switch
            {
                FilterConst.StudentFirstNameSort => r => r.StudentId,
                FilterConst.DeptIdSort => r => r.Student.StudentDetails.First().Branch,
                FilterConst.CreatedAtSort => r => r.CreatedAt,
                _ => j => j.Id
            };
        }
        Expression<Func<Resume, int>> orderThenBy = r => r.Id;

        (int totalCount, List<ResumeUploadDTO> resumeDataListing) = await _unitOfWork.ResumeRepository.GetListPaginated(
            expression,
            x => new ResumeUploadDTO
            {
                StudentName = $"{x.Student.UserDetails.Select(ud => ud.FirstName).FirstOrDefault()} {x.Student.UserDetails.Select(ud => ud.MiddleName).FirstOrDefault()} {x.Student.UserDetails.Select(ud => ud.LastName).FirstOrDefault()}",
                OriginalFileName = x.ResumeName,
                ResumePath = x.ResumeFileUrl,
                StudentId = x.StudentId,
                StudentEmail = x.Student.Email,
                ResumeId = x.Id,
                Branch = x.Student.StudentDetails.Select(ud => ud.BranchNavigation.Name).FirstOrDefault(),
                UploadDate = x.CreatedAt
            },
            orderBy,
            r => r.Id,
            isAscending,
            paginationRequest.CurrentPage,
            paginationRequest.PageSize
        );

        return new PaginationDTO<ResumeUploadDTO>
        {
            StartIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + 1,
            EndIndex = (paginationRequest.CurrentPage - 1) * paginationRequest.PageSize + resumeDataListing.Count,
            CurrentPage = paginationRequest.CurrentPage,
            TotalPages = (int)Math.Ceiling((double)totalCount / paginationRequest.PageSize),
            Items = resumeDataListing,
            TotalRecords = totalCount
        };
    }


}
