using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PlacementPortal.DAL.Models;

namespace PlacementPortal.DAL.Data;

public partial class PlacementPortalDbContext : DbContext
{
    public PlacementPortalDbContext(DbContextOptions<PlacementPortalDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ApplicationStatus> ApplicationStatuses { get; set; }

    public virtual DbSet<Board> Boards { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<CompanyJobListing> CompanyJobListings { get; set; }

    public virtual DbSet<CompanyProfile> CompanyProfiles { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<JobApplication> JobApplications { get; set; }

    public virtual DbSet<JobTitle> JobTitles { get; set; }

    public virtual DbSet<PlacedStudent> PlacedStudents { get; set; }

    public virtual DbSet<Resume> Resumes { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<StudentDetail> StudentDetails { get; set; }

    public virtual DbSet<UserAccount> UserAccounts { get; set; }

    public virtual DbSet<UserDetail> UserDetails { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApplicationStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("application_statuses_pkey");

            entity.ToTable("application_statuses");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusTitle)
                .HasMaxLength(100)
                .HasColumnName("status_title");
        });

        modelBuilder.Entity<Board>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("boards_pkey");

            entity.ToTable("boards");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsDeleted)
                .IsRequired()
                .HasDefaultValueSql("true")
                .HasColumnName("is_deleted");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .HasColumnName("title");
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("cities_pkey");

            entity.ToTable("cities");

            entity.HasIndex(e => e.Name, "cities_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.StateId).HasColumnName("state_id");

            entity.HasOne(d => d.State).WithMany(p => p.Cities)
                .HasForeignKey(d => d.StateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("cities_state_id_fkey");
        });

        modelBuilder.Entity<CompanyJobListing>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("company_job_listings_pkey");

            entity.ToTable("company_job_listings");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ApplicationEndDate).HasColumnName("application_end_date");
            entity.Property(e => e.ApplicationStartDate).HasColumnName("application_start_date");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.MaxBacklogsAllowed).HasColumnName("max_backlogs_allowed");
            entity.Property(e => e.MaximumSalary)
                .HasPrecision(10, 2)
                .HasColumnName("maximum_salary");
            entity.Property(e => e.MinCgpaRequired)
                .HasPrecision(4, 2)
                .HasColumnName("min_cgpa_required");
            entity.Property(e => e.MinimumSalary)
                .HasPrecision(10, 2)
                .HasColumnName("minimum_salary");
            entity.Property(e => e.ModifiedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("modified_at");
            entity.Property(e => e.ModifiedBy).HasColumnName("modified_by");
            entity.Property(e => e.PositionId).HasColumnName("position_id");
            entity.Property(e => e.SalaryUnit)
                .HasMaxLength(50)
                .HasColumnName("salary_unit");

            entity.HasOne(d => d.Company).WithMany(p => p.CompanyJobListings)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("company_job_listings_company_id_fkey");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CompanyJobListingCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("company_job_listings_created_by_fkey");

            entity.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.CompanyJobListingModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("company_job_listings_modified_by_fkey");

            entity.HasOne(d => d.Position).WithMany(p => p.CompanyJobListings)
                .HasForeignKey(d => d.PositionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("company_job_listings_position_id_fkey");
        });

        modelBuilder.Entity<CompanyProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("company_profiles_pkey");

            entity.ToTable("company_profiles");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyType)
                .HasMaxLength(100)
                .HasColumnName("company_type");
            entity.Property(e => e.CompanyWebsite)
                .HasMaxLength(255)
                .HasColumnName("company_website");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValueSql("true")
                .HasColumnName("is_deleted");
            entity.Property(e => e.Location).HasColumnName("location");
            entity.Property(e => e.ModifiedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("modified_at");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("departments_pkey");

            entity.ToTable("departments");

            entity.HasIndex(e => e.Name, "departments_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsDeleted)
                .IsRequired()
                .HasDefaultValueSql("true")
                .HasColumnName("is_deleted");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<JobApplication>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("job_applications_pkey");

            entity.ToTable("job_applications");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AppliedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("applied_date");
            entity.Property(e => e.ApplyStatus).HasColumnName("apply_status");
            entity.Property(e => e.CompanyListingId).HasColumnName("company_listing_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.ModifiedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("modified_at");
            entity.Property(e => e.ModifiedBy).HasColumnName("modified_by");
            entity.Property(e => e.ModifiedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("modified_date");
            entity.Property(e => e.StudentId).HasColumnName("student_id");

            entity.HasOne(d => d.ApplyStatusNavigation).WithMany(p => p.JobApplications)
                .HasForeignKey(d => d.ApplyStatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("job_applications_apply_status_fkey");

            entity.HasOne(d => d.CompanyListing).WithMany(p => p.JobApplications)
                .HasForeignKey(d => d.CompanyListingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("job_applications_company_listing_id_fkey");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.JobApplicationCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("job_applications_created_by_fkey");

            entity.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.JobApplicationModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("job_applications_modified_by_fkey");

            entity.HasOne(d => d.Student).WithMany(p => p.JobApplicationStudents)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("job_applications_student_id_fkey");
        });

        modelBuilder.Entity<JobTitle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("job_titles_pkey");

            entity.ToTable("job_titles");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValueSql("true")
                .HasColumnName("is_deleted");
            entity.Property(e => e.ModifiedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("modified_at");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .HasColumnName("title");
        });

        modelBuilder.Entity<PlacedStudent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("placed_students_pkey");

            entity.ToTable("placed_students");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.JoiningDate).HasColumnName("joining_date");
            entity.Property(e => e.ModifiedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("modified_at");
            entity.Property(e => e.PlacedDate).HasColumnName("placed_date");
            entity.Property(e => e.StudentId).HasColumnName("student_id");

            entity.HasOne(d => d.Company).WithMany(p => p.PlacedStudents)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("placed_students_company_id_fkey");

            entity.HasOne(d => d.Student).WithMany(p => p.PlacedStudents)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("placed_students_student_id_fkey");
        });

        modelBuilder.Entity<Resume>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("resumes_pkey");

            entity.ToTable("resumes");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.ModifiedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("modified_at");
            entity.Property(e => e.ResumeFileUrl)
                .HasMaxLength(500)
                .HasColumnName("resume_file_url");
            entity.Property(e => e.ResumeName)
                .HasMaxLength(100)
                .HasColumnName("resume_name");
            entity.Property(e => e.StudentId).HasColumnName("student_id");

            entity.HasOne(d => d.Student).WithMany(p => p.Resumes)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("resumes_student_id_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("states_pkey");

            entity.ToTable("states");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<StudentDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("student_details_pkey");

            entity.ToTable("student_details");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BacklogAtkt).HasColumnName("backlog_atkt");
            entity.Property(e => e.Birthdate).HasColumnName("birthdate");
            entity.Property(e => e.Branch).HasColumnName("branch");
            entity.Property(e => e.Cgpa)
                .HasPrecision(4, 2)
                .HasColumnName("cgpa");
            entity.Property(e => e.Cpi)
                .HasPrecision(4, 2)
                .HasColumnName("cpi");
            entity.Property(e => e.CpiDiploma)
                .HasPrecision(4, 2)
                .HasColumnName("cpi_diploma");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.EnrollmentYear).HasColumnName("enrollment_year");
            entity.Property(e => e.HscBoard).HasColumnName("hsc_board");
            entity.Property(e => e.HscPassingYear).HasColumnName("hsc_passing_year");
            entity.Property(e => e.HscPercentage)
                .HasPrecision(5, 2)
                .HasColumnName("hsc_percentage");
            entity.Property(e => e.InterestedForPlacements)
                .IsRequired()
                .HasDefaultValueSql("true")
                .HasColumnName("interested_for_placements");
            entity.Property(e => e.ModifiedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("modified_at");
            entity.Property(e => e.PendingBacklog).HasColumnName("pending_backlog");
            entity.Property(e => e.PlacedAlready).HasColumnName("placed_already");
            entity.Property(e => e.SemSpi)
                .HasPrecision(4, 2)
                .HasColumnName("sem_spi");
            entity.Property(e => e.SscBoard).HasColumnName("ssc_board");
            entity.Property(e => e.SscPassingYear).HasColumnName("ssc_passing_year");
            entity.Property(e => e.SscPercentage)
                .HasPrecision(5, 2)
                .HasColumnName("ssc_percentage");
            entity.Property(e => e.StudentId).HasColumnName("student_id");

            entity.HasOne(d => d.BranchNavigation).WithMany(p => p.StudentDetails)
                .HasForeignKey(d => d.Branch)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("student_details_branch_fkey");

            entity.HasOne(d => d.HscBoardNavigation).WithMany(p => p.StudentDetailHscBoardNavigations)
                .HasForeignKey(d => d.HscBoard)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("student_details_hsc_board_fkey");

            entity.HasOne(d => d.SscBoardNavigation).WithMany(p => p.StudentDetailSscBoardNavigations)
                .HasForeignKey(d => d.SscBoard)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("student_details_ssc_board_fkey");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentDetails)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("student_details_student_id_fkey");
        });

        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_accounts_pkey");

            entity.ToTable("user_accounts");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("true")
                .HasColumnName("is_active");
            entity.Property(e => e.IsInitialLogin)
                .IsRequired()
                .HasDefaultValueSql("true")
                .HasColumnName("is_initial_login");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
            entity.Property(e => e.RoleId).HasColumnName("role_id");

            entity.HasOne(d => d.Role).WithMany(p => p.UserAccounts)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_accounts_role_id_fkey");
        });

        modelBuilder.Entity<UserDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_details_pkey");

            entity.ToTable("user_details");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .HasColumnName("address");
            entity.Property(e => e.CityId).HasColumnName("city_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.DepartmentId).HasColumnName("department_id");
            entity.Property(e => e.Designation).HasColumnName("designation");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .HasColumnName("first_name");
            entity.Property(e => e.Gender)
                .HasMaxLength(30)
                .HasColumnName("gender");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("true")
                .HasColumnName("is_active");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.MiddleName)
                .HasMaxLength(50)
                .HasColumnName("middle_name");
            entity.Property(e => e.ModifiedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("modified_at");
            entity.Property(e => e.Phone).HasColumnName("phone");
            entity.Property(e => e.Photo)
                .HasMaxLength(255)
                .HasColumnName("photo");
            entity.Property(e => e.StateId).HasColumnName("state_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.City).WithMany(p => p.UserDetails)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("user_details_city_id_fkey");

            entity.HasOne(d => d.Department).WithMany(p => p.UserDetails)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("user_details_department_id_fkey");

            entity.HasOne(d => d.State).WithMany(p => p.UserDetails)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("user_details_state_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.UserDetails)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_details_user_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
