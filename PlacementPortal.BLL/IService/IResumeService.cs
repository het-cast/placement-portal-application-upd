using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IResumeService
{
    PaginationDTO<ResumeUploadDTO> GetResumesPaginated(PaginationRequestDTO paginatedData);
}  
