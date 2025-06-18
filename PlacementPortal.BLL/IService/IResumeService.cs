using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IResumeService
{
    ResumeUploadDTO GetResumeForStudent();
    
    PaginationDTO<ResumeUploadDTO> GetResumesPaginated(PaginationRequestDTO paginatedData);
}  
