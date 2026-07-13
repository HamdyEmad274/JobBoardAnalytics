namespace JobBoardAnalytics.Data
{
    /// <summary>
    /// EF Core entity — carried forward from Session_Revision_JobBoard, unchanged.
    /// </summary>
    public class CandidateEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public ICollection<ApplicationEntity> Applications { get; set; } = new List<ApplicationEntity>();
    }
}
