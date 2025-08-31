using Microsoft.AspNetCore.Mvc;
using PackageIssueTracker.API.Models;
using PackageIssueTracker.API.Services;

namespace PackageIssueTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PackageIssuesController : ControllerBase
    {
        private readonly IPackageIssueService _service;

        public PackageIssuesController(IPackageIssueService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PackageIssue>>> GetIssues()
        {
            var issues = await _service.GetAllIssuesAsync();
            return Ok(issues);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PackageIssue>> GetIssue(int id)
        {
            var issue = await _service.GetIssueByIdAsync(id);
            if (issue == null)
                return NotFound();

            return Ok(issue);
        }

        [HttpPost]
        public async Task<ActionResult<PackageIssue>> CreateIssue(PackageIssue packageIssue)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdIssue = await _service.CreateIssueAsync(packageIssue);
            return CreatedAtAction(nameof(GetIssue), new { id = createdIssue.Id }, createdIssue);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateIssue(int id, PackageIssue packageIssue)
        {
            if (id != packageIssue.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updatedIssue = await _service.UpdateIssueAsync(packageIssue);
                return Ok(updatedIssue);
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIssue(int id)
        {
            var deleted = await _service.DeleteIssueAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpPost("{id}/ai-suggest")]
        public async Task<ActionResult<string>> GetAiSuggestion(int id)
        {
            try
            {
                var suggestion = await _service.GetAiSuggestionAsync(id);
                return Ok(new { suggestion });
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
        }

        [HttpGet("statistics")]
        public async Task<ActionResult<IssueStatistics>> GetStatistics()
        {
            try
            {
                var statistics = await _service.GetStatisticsAsync();
                return Ok(statistics);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error retrieving statistics");
            }
        }
    }
}
