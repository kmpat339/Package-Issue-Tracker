using PackageIssueTracker.API.Models;

namespace PackageIssueTracker.API.Repositories
{
    public interface IPackageIssueRepository
    {
        Task<IEnumerable<PackageIssue>> GetAllAsync();
        Task<PackageIssue?> GetByIdAsync(int id);
        Task<PackageIssue> CreateAsync(PackageIssue packageIssue);
        Task<PackageIssue> UpdateAsync(PackageIssue packageIssue);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
