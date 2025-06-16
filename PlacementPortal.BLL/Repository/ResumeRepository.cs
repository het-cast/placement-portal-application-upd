using Microsoft.EntityFrameworkCore;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.DAL.Data;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Repository;

public class ResumeRepository : GenericRepository<Resume>, IResumeRepository
{

    private readonly PlacementPortalDbContext _context;

    public ResumeRepository(PlacementPortalDbContext placementPortalDbContext) : base(placementPortalDbContext)
    {
        _context = placementPortalDbContext;
    }

    // public (int TotalCount, List<Resume>) GetResumesPaginated(PaginationRequestDTO paginationRequest){
    //     var query = _context.Resumes
    //                         .Include(r => r.Student)
    //                             .ThenInclude(r => r.UserDetails)
    //                         .Include(r => r.Student.StudentDetails);
    //     if(!string.IsNullOrEmpty(paginationRequest.SearchFilter)){
    //         string keyword = paginationRequest.SearchFilter.ToLower();

    //         query = query.Where(x => 
    //         x.Student.UserDetails.Any(ud => ud.FirstName.ToLower().Contains(keyword)) // Use Any for filtering
    //     );
    //     }
    // }

    // ResumeRepository.cs (or via GenericRepo)
    // public IQueryable<Resume> GetAllResumesWithUserInfo()
    // {
    //     return _context.Resumes
    //                    .Select(r => new Resume{
    //                     r.ResumeName,
    //                     r.StudentId,
    //                     r.Id,
    //                     r.ResumeFileUrl,
    //                     r.Student.UserDetails.Select(ud => ud.FirstName)
    //                    })
    // }


}
