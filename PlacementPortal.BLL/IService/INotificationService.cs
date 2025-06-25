using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface INotificationService
{
    Task<OperationStatusDTO> SaveNotificationForSpecificUser(int userId, string message);

    Task<OperationStatusDTO> SaveNotificationAsyncsForAllStudents(string message);

    Task NotifyUserAsync(string userId, string message);
    
    Task NotifyRoleAsync(string role, string message);

    Task<List<NotificationDTO>> RetrieveNotificationsForCurrentUser();

    Task<OperationStatusDTO> ReadAllNotificationsOfCurrentUser();
}
