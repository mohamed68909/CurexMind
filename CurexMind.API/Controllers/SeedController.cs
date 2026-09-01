using CurexMind.API.Abstractions.Consts;
using CurexMind.API.Data;
using CurexMind.API.Entities;
using CurexMind.API.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CurexMind.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = DefaultRoles.Admin.Name)]
    public class SeedController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IWebHostEnvironment _environment;

        public SeedController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _environment = environment;
        }

        [HttpPost]
        public async Task<IActionResult> SeedMockData()
        {
            if (_environment.IsProduction())
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { error = "Database seeding via HTTP endpoint is disabled in Production environment." });
            }

            try
            {
                await DbSeeder.SeedMockDataAsync(_context);
                return Ok(new { message = "Mock data seeded successfully! 50 Doctors, 300 Patients, 1000 Appointments, 500 Reviews, 300 Invoices, 50 Stays generated." });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred while seeding database records." });
            }
        }
    }
}
