using System.Linq.Expressions;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Service;

public class ResumeService : IResumeService
{
    private readonly IUnitOfWork _unitOfWork;

    public ResumeService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // public PaginationDTO<ResumeUploadDTO> GetResumesPaginated(){
    //     // var resumes = _unitOfWork.ResumeRepository.GetListPaginated()
    // }

    public PaginationDTO<ResumeUploadDTO> GetResumesPaginated(PaginationRequestDTO paginationRequest)
    {


        Expression<Func<Resume, bool>> expression = r => true;
        Expression<Func<Resume, int>> orderBy = r => r.StudentId;
        Expression<Func<Resume, int>> orderThenBy = r => r.Id;

        var (totalCount, resumeDataListing) = _unitOfWork.ResumeRepository.GetListPaginated(
            expression,
            x => new ResumeUploadDTO
            {
                StudentName = $"{x.Student.UserDetails.Select(ud => ud.FirstName).FirstOrDefault()} {x.Student.UserDetails.Select(ud => ud.MiddleName).FirstOrDefault()} {x.Student.UserDetails.Select(ud => ud.LastName).FirstOrDefault()}",
                OriginalFileName = x.ResumeName,
                ResumePath = x.ResumeFileUrl,
                StudentId = x.StudentId,
                StudentEmail = x.Student.Email,
                ResumeId = x.Id 
            },
            r => r.StudentId,
            r => r.Id,
            true,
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

        // var query = _unitOfWork.ResumeRepository.GetAllResumesWithUserInfo();

        // var today = DateTime.Today;
        // // if (!string.IsNullOrEmpty(paginatedData.SearchFilter))
        // // {
        // //     switch (paginatedData.DateSelect.ToLower())
        // //     {
        // //         case "thisyear":
        // //             query = query.Where(r => r.UploadedAt.Year == today.Year);
        // //             break;
        // //         case "currentmonth":
        // //             query = query.Where(r => r.UploadedAt.Month == today.Month && r.UploadedAt.Year == today.Year);
        // //             break;
        // //         case "overall":
        // //             break;
        // //     }
        // // }

        // int page = paginatedData.CurrentPage;
        // int pageSize = paginatedData.PageSize;
        // int totalCount = query.Count();

        // var data = query
        //             .OrderByDescending(r => r.Id)
        //             .Skip((page - 1) * pageSize)
        //             .Take(pageSize)
        //             .Select(r => new ResumeUploadDTO
        //             {
        //                 OriginalFileName = r.ResumeName,
        //                 ResumePath = r.ResumeFileUrl,
        //                 StudentName = $"{r.Student.UserDetails.Select(ud => ud.FirstName).FirstOrDefault()} {r.Student.UserDetails.Select(ud => ud.MiddleName).FirstOrDefault()} {r.Student.UserDetails.Select(ud => ud.LastName).FirstOrDefault()}",
        //                 StudentId = r.,
        //                 Branch = r.UserAccount.StudentDetails.Branch
        //             })
        //             .ToList();

        // return new PaginationDTO<ResumeUploadDTO>
        // {
        //     Data = data,
        //     TotalRecords = totalCount,
        //     PageNumber = page,
        //     PageSize = pageSize
        // };
    }


}
