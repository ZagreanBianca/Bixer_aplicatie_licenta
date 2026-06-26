using Bixer.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bixer.Api.Controllers
{
    [Route("api/[controller]")] 
    [ApiController]
    public class SavedJobsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SavedJobsController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/SavedJobs
        [HttpPost]
        public async Task<IActionResult> SaveJob(SavedJob job)
        {
            _context.SavedJobs.Add(job);
            await _context.SaveChangesAsync();
            return Ok(job);
        }

        // GET: api/SavedJobs/{email}
        [HttpGet("{email}")]
        public async Task<IActionResult> GetFavorites(string email)
        {
            var favorites = await _context.SavedJobs
                .Where(f => f.UserEmail == email)
                .ToListAsync();
            return Ok(favorites);
        }

        // DELETE: api/SavedJobs/delete
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteSavedJob(string email, string title)
        {
            var job = await _context.SavedJobs
                .FirstOrDefaultAsync(j => j.UserEmail == email && j.Title == title);

            if (job == null) return NotFound("Jobul nu a fost găsit.");

            _context.SavedJobs.Remove(job);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Sters cu succes" });
        }
    }
}