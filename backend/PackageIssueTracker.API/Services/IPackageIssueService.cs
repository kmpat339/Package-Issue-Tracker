using PackageIssueTracker.API.Models;

namespace PackageIssueTracker.API.Services
{
    public interface IPackageIssueService
    {
        Task<IEnumerable<PackageIssue>> GetAllIssuesAsync();
        Task<PackageIssue?> GetIssueByIdAsync(int id);
        Task<PackageIssue> CreateIssueAsync(PackageIssue packageIssue);
        Task<PackageIssue> UpdateIssueAsync(PackageIssue packageIssue);
        Task<bool> DeleteIssueAsync(int id);
        Task<string> GetAiSuggestionAsync(int id);
        Task<IssueStatistics> GetStatisticsAsync();
    }
}
