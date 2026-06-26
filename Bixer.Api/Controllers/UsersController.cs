using Bixer.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bixer.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            if (await _context.Users.AnyAsync(u => u.Email == user.Email))
                return BadRequest("Email-ul există deja.");

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User loginData)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Email == loginData.Email && u.Password == loginData.Password);

            if (user == null) return Unauthorized("Email sau parolă greșită.");
            return Ok(user);
        }

          [HttpPut("update")]
            public async Task<IActionResult> UpdateProfile(User updatedData)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == updatedData.Email);
                if (user == null) return NotFound("Utilizatorul nu a fost găsit.");

                
                user.FullName = updatedData.FullName;
                user.Phone = updatedData.Phone;
                user.Education = updatedData.Education;
                user.Skills = updatedData.Skills;
                user.Level = updatedData.Level;
                user.Domain = updatedData.Domain;

                await _context.SaveChangesAsync();
                return Ok(user);
            }
        
    }
}