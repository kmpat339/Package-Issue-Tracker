using PackageIssueTracker.API.Models;
using PackageIssueTracker.API.Repositories;

namespace PackageIssueTracker.API.Services
{
    public class PackageIssueService : IPackageIssueService
    {
        private readonly IPackageIssueRepository _repository;

        public PackageIssueService(IPackageIssueRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<PackageIssue>> GetAllIssuesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<PackageIssue?> GetIssueByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<PackageIssue> CreateIssueAsync(PackageIssue packageIssue)
        {
            packageIssue.CreatedAt = DateTime.UtcNow;
            return await _repository.CreateAsync(packageIssue);
        }

        public async Task<PackageIssue> UpdateIssueAsync(PackageIssue packageIssue)
        {
            var existingIssue = await _repository.GetByIdAsync(packageIssue.Id);
            if (existingIssue == null)
                throw new ArgumentException("Issue not found");

            existingIssue.TrackingId = packageIssue.TrackingId;
            existingIssue.Description = packageIssue.Description;
            existingIssue.Status = packageIssue.Status;

            return await _repository.UpdateAsync(existingIssue);
        }

        public async Task<bool> DeleteIssueAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<string> GetAiSuggestionAsync(int id)
        {
            var issue = await _repository.GetByIdAsync(id);
            if (issue == null)
                throw new ArgumentException("Issue not found");

            // Placeholder AI suggestion service
            // In a real implementation, this would call OpenAI API
            var suggestions = new[]
            {
                "Check if the package was delivered to the correct address",
                "Verify the tracking number is correct and active",
                "Contact the shipping carrier for more detailed information",
                "Check if there are any delivery restrictions in the area",
                "Verify the recipient's contact information is up to date",
                "Consider if weather conditions might be affecting delivery",
                "Check if the package requires signature confirmation",
                "Verify the package dimensions and weight are within limits"
            };

            var random = new Random();
            var suggestion = suggestions[random.Next(suggestions.Length)];

            // Update the issue with the AI suggestion
            issue.AiSuggestion = suggestion;
            await _repository.UpdateAsync(issue);

            return suggestion;
        }

        public async Task<IssueStatistics> GetStatisticsAsync()
        {
            var allIssues = await _repository.GetAllAsync();
            var issuesList = allIssues.ToList();
            var totalIssues = issuesList.Count;
            var openIssues = issuesList.Count(x => x.Status.Equals("Open", StringComparison.OrdinalIgnoreCase));
            var inProgressIssues = issuesList.Count(x => x.Status.Equals("In Progress", StringComparison.OrdinalIgnoreCase));
            var resolvedIssues = issuesList.Count(x => x.Status.Equals("Resolved", StringComparison.OrdinalIgnoreCase));
            var resolutionRate = totalIssues > 0 ? (double)resolvedIssues / totalIssues * 100 : 0;
            var now = DateTime.UtcNow;
            var issuesThisWeek = issuesList.Count(x => x.CreatedAt >= now.AddDays(-7));
            var issuesThisMonth = issuesList.Count(x => x.CreatedAt >= now.AddMonths(-1));
            
            return new IssueStatistics
            {
                TotalIssues = totalIssues,
                OpenIssues = openIssues,
                InProgressIssues = inProgressIssues,
                ResolvedIssues = resolvedIssues,
                ResolutionRate = Math.Round(resolutionRate, 1),
                IssuesThisWeek = issuesThisWeek,
                IssuesThisMonth = issuesThisMonth
            };
        }
    }
}
