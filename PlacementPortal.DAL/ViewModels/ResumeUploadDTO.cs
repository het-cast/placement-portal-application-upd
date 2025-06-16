namespace PlacementPortal.DAL.ViewModels;
using Microsoft.AspNetCore.Http;
public class ResumeUploadDTO
{
    public int? ResumeId { get ; set ; }

    public int? StudentId { get ; set ; }

    public string? StudentEmail { get ; set ; }

    public string? StudentName { get ; set ;}

    public IFormFile? ResumeFile { get; set; }

    public string? ResumePath { get; set; }

    public string? OriginalFileName { get ; set ; }
}
