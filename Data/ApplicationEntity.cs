namespace JobBoardAnalytics.Data
{
    /// <summary>
    /// Junction entity — carried forward from Session_Revision_JobBoard, unchanged.
    /// Connects Candidates to Jobs, with extra payload (AppliedAt, Status).
    /// </summary>
    public class ApplicationEntity
    {
        public int Id { get; set; }
        public DateTime AppliedAt { get; set; }
        public string Status { get; set; } = "Pending";

        public int JobId { get; set; }
        public JobEntity Job { get; set; } = null!;

        public int CandidateId { get; set; }
        public CandidateEntity Candidate { get; set; } = null!;
    }
}
