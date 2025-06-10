using System;
using System.Collections.Generic;

namespace PlacementPortal.DAL.Models;

public partial class CompanyJobListing
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int PositionId { get; set; }

    public DateOnly ApplicationStartDate { get; set; }

    public DateOnly ApplicationEndDate { get; set; }

    public decimal? MinCgpaRequired { get; set; }

    public int? MaxBacklogsAllowed { get; set; }

    public decimal? MinimumSalary { get; set; }

    public decimal? MaximumSalary { get; set; }

    public string? SalaryUnit { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public int CreatedBy { get; set; }

    public int? ModifiedBy { get; set; }

    public virtual CompanyProfile Company { get; set; } = null!;

    public virtual UserAccount CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<JobApplication> JobApplications { get; } = new List<JobApplication>();

    public virtual UserAccount? ModifiedByNavigation { get; set; }

    public virtual ICollection<PlacedStudent> PlacedStudents { get; } = new List<PlacedStudent>();

    public virtual JobTitle Position { get; set; } = null!;
}
