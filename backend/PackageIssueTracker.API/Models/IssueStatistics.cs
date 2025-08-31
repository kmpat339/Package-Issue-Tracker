namespace PackageIssueTracker.API.Models
{
    public class IssueStatistics
    {
        public int TotalIssues { get; set; }
        public int OpenIssues { get; set; }
        public int InProgressIssues { get; set; }
        public int ResolvedIssues { get; set; }
        public double ResolutionRate { get; set; }
        public int IssuesThisWeek { get; set; }
        public int IssuesThisMonth { get; set; }
    }
}
