namespace JobBoardAnalytics.Data
{
    /// <summary>
    /// EF Core entity — carried forward from Session_Revision_JobBoard, unchanged.
    /// </summary>
    public class CompanyEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;

        public ICollection<JobEntity> Jobs { get; set; } = new List<JobEntity>();
    }
}
