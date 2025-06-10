namespace PlacementPortal.DAL.ViewModels;

public class StudentAcademicDetailsDTO
{
    public int StudentId { get; set; }

    public decimal SscPercentage { get; set; }

    public long EnrollementNumber { get ; set ; }

    public int DepartmentId { get ; set ; }

    public string SscBoard { get; set; }

    public int SscPassingYear { get; set; }

    public decimal HscPercentage { get; set; }

    public string HscBoard { get; set; }

    public short HscPassingYear { get; set; }

    public decimal? CpiDiploma { get; set; }

    public int? EnrollmentYear { get; set; }

    public DateOnly Birthdate { get; set; }

    public int Branch { get; set; }

    public bool? InterestedForPlacements { get; set; }

    public bool PlacedAlready { get; set; }

    public bool? BacklogAtkt { get; set; }

    public int PendingBacklog { get; set; }

    public decimal Cgpa { get; set; }

    public decimal Cpi { get; set; }
}
