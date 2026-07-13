namespace JobBoardAnalytics.Data
{
    /// <summary>
    /// EF Core entity representing a Job posting.
    /// Carried forward from Session_Revision_JobBoard, unchanged except for the new
    /// Events collection added in this session's Block 2.
    /// </summary>
    public class JobEntity
    {
        // Carried forward from Session_Revision_JobBoard — unchanged
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public DateTime PostedAt { get; set; }
        public bool IsActive { get; set; }

        public int CompanyId { get; set; }
        public CompanyEntity Company { get; set; } = null!;

        public ICollection<ApplicationEntity> Applications { get; set; } = new List<ApplicationEntity>();

        // =====================================================
        // TODO [BLOCK 2]: Add the new Events collection navigation property.
        //   public ICollection<JobPostingEvent> Events { get; set; } = new List<JobPostingEvent>();
        // =====================================================
    }
}
