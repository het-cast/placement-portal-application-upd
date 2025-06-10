using System;
using System.Collections.Generic;

namespace PlacementPortal.DAL.Models;

public partial class UserAccount
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int RoleId { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsInitialLogin { get; set; }

    public virtual ICollection<CompanyJobListing> CompanyJobListingCreatedByNavigations { get; } = new List<CompanyJobListing>();

    public virtual ICollection<CompanyJobListing> CompanyJobListingModifiedByNavigations { get; } = new List<CompanyJobListing>();

    public virtual ICollection<JobApplication> JobApplicationCreatedByNavigations { get; } = new List<JobApplication>();

    public virtual ICollection<JobApplication> JobApplicationModifiedByNavigations { get; } = new List<JobApplication>();

    public virtual ICollection<JobApplication> JobApplicationStudents { get; } = new List<JobApplication>();

    public virtual ICollection<PlacedStudent> PlacedStudents { get; } = new List<PlacedStudent>();

    public virtual ICollection<Resume> Resumes { get; } = new List<Resume>();

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<StudentDetail> StudentDetails { get; } = new List<StudentDetail>();

    public virtual ICollection<UserDetail> UserDetails { get; } = new List<UserDetail>();
}
