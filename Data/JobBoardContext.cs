using Microsoft.EntityFrameworkCore;

namespace JobBoardAnalytics.Data
{
    /// <summary>
    /// EF Core DbContext — carried forward from Session_Revision_JobBoard.
    /// Block 2 of this session adds a new DbSet + OnModelCreating block for JobPostingEvent.
    /// </summary>
    public class JobBoardContext : DbContext
    {
        // Carried forward from Session_Revision_JobBoard — unchanged
        public DbSet<JobEntity> Jobs { get; set; }
        public DbSet<CompanyEntity> Companies { get; set; }
        public DbSet<CandidateEntity> Candidates { get; set; }
        public DbSet<ApplicationEntity> Applications { get; set; }

        // =====================================================
        // TODO [BLOCK 2]: Add the new DbSet.
        //   public DbSet<JobPostingEvent> JobPostingEvents { get; set; }
        // =====================================================

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=JobBoardRevision;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Carried forward from Session_Revision_JobBoard — unchanged
            modelBuilder.Entity<JobEntity>(entity =>
            {
                entity.HasKey(j => j.Id);
                entity.Property(j => j.Title).IsRequired().HasMaxLength(150);
                entity.Property(j => j.Salary).HasPrecision(18, 2);

                entity.HasOne(j => j.Company)
                      .WithMany(c => c.Jobs)
                      .HasForeignKey(j => j.CompanyId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ApplicationEntity>(entity =>
            {
                entity.HasOne(a => a.Job)
                      .WithMany(j => j.Applications)
                      .HasForeignKey(a => a.JobId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Candidate)
                      .WithMany(c => c.Applications)
                      .HasForeignKey(a => a.CandidateId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =====================================================
            // TODO [BLOCK 2]: Add the new JobPostingEvent configuration block.
            //   modelBuilder.Entity<JobPostingEvent>(entity =>
            //   {
            //       entity.HasOne(e => e.Job)
            //             .WithMany(j => j.Events)
            //             .HasForeignKey(e => e.JobId)
            //             .OnDelete(DeleteBehavior.Cascade);
            //   });
            // =====================================================
        }
    }
}
