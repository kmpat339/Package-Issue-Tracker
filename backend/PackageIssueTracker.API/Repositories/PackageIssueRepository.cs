using Microsoft.EntityFrameworkCore;
using PackageIssueTracker.API.Data;
using PackageIssueTracker.API.Models;

namespace PackageIssueTracker.API.Repositories
{
    public class PackageIssueRepository : IPackageIssueRepository
    {
        private readonly ApplicationDbContext _context;

        public PackageIssueRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PackageIssue>> GetAllAsync()
        {
            return await _context.PackageIssues
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<PackageIssue?> GetByIdAsync(int id)
        {
            return await _context.PackageIssues.FindAsync(id);
        }

        public async Task<PackageIssue> CreateAsync(PackageIssue packageIssue)
        {
            _context.PackageIssues.Add(packageIssue);
            await _context.SaveChangesAsync();
            return packageIssue;
        }

        public async Task<PackageIssue> UpdateAsync(PackageIssue packageIssue)
        {
            _context.Entry(packageIssue).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return packageIssue;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var packageIssue = await _context.PackageIssues.FindAsync(id);
            if (packageIssue == null)
                return false;

            _context.PackageIssues.Remove(packageIssue);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.PackageIssues.AnyAsync(x => x.Id == id);
        }
    }
}
