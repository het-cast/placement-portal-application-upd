namespace PlacementPortal.DAL.ViewModels;

public class AdminDashboardDTO
{
  public int TotalActiveStudents { get ; set ; }

  public int TotalActiveTPOs { get ; set ; }

  public List<AuditLogDTO>? AuditLogs { get ; set ; }

}
