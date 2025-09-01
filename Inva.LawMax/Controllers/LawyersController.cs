using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inva.LawMax.Data;
using Inva.LawMax.Entities;

namespace Inva.LawMax.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LawyersController : ControllerBase
    {
        private readonly LawMaxDbContext _context;

        public LawyersController(LawMaxDbContext context)
        {
            _context = context;
        }

        // GET: api/Lawyers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetLawyers()
        {
            var lawyers = await _context.Lawyers
                .Include(l => l.Cases)
                .Select(l => new
                {
                    l.Id,
                    l.FirstName,
                    l.LastName,
                    FullName = $"{l.FirstName} {l.LastName}",
                    l.Email,
                    l.PhoneNumber,
                    l.LicenseNumber,
                    l.Specialization,
                    l.CreatedDate,
                    CaseCount = l.Cases.Count(),
                    ActiveCases = l.Cases.Count(c => c.Status == CaseStatus.Open || c.Status == CaseStatus.InProgress)
                })
                .ToListAsync();

            return Ok(lawyers);
        }

        // GET: api/Lawyers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetLawyer(int id)
        {
            var lawyer = await _context.Lawyers
                .Include(l => l.Cases)
                    .ThenInclude(c => c.Hearings)
                .Where(l => l.Id == id)
                .Select(l => new
                {
                    l.Id,
                    l.FirstName,
                    l.LastName,
                    FullName = $"{l.FirstName} {l.LastName}",
                    l.Email,
                    l.PhoneNumber,
                    l.LicenseNumber,
                    l.Specialization,
                    l.CreatedDate,
                    Cases = l.Cases.Select(c => new
                    {
                        c.Id,
                        c.CaseNumber,
                        c.Title,
                        c.Status,
                        c.CaseType,
                        c.StartDate,
                        c.ClientName,
                        HearingCount = c.Hearings.Count()
                    })
                })
                .FirstOrDefaultAsync();

            if (lawyer == null)
            {
                return NotFound();
            }

            return Ok(lawyer);
        }

        // POST: api/Lawyers
        [HttpPost]
        public async Task<ActionResult<Lawyer>> PostLawyer(CreateLawyerRequest request)
        {
            // Check if email already exists
            if (await _context.Lawyers.AnyAsync(l => l.Email == request.Email))
            {
                return BadRequest("A lawyer with this email already exists.");
            }

            // Check if license number already exists
            if (!string.IsNullOrEmpty(request.LicenseNumber) && 
                await _context.Lawyers.AnyAsync(l => l.LicenseNumber == request.LicenseNumber))
            {
                return BadRequest("A lawyer with this license number already exists.");
            }

            var lawyer = new Lawyer
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                LicenseNumber = request.LicenseNumber,
                Specialization = request.Specialization,
                CreatedDate = DateTime.UtcNow
            };

            _context.Lawyers.Add(lawyer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLawyer), new { id = lawyer.Id }, lawyer);
        }

        // PUT: api/Lawyers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLawyer(int id, UpdateLawyerRequest request)
        {
            var lawyer = await _context.Lawyers.FindAsync(id);
            if (lawyer == null)
            {
                return NotFound();
            }

            // Check if email already exists for other lawyers
            if (await _context.Lawyers.AnyAsync(l => l.Email == request.Email && l.Id != id))
            {
                return BadRequest("A lawyer with this email already exists.");
            }

            // Check if license number already exists for other lawyers
            if (!string.IsNullOrEmpty(request.LicenseNumber) && 
                await _context.Lawyers.AnyAsync(l => l.LicenseNumber == request.LicenseNumber && l.Id != id))
            {
                return BadRequest("A lawyer with this license number already exists.");
            }

            lawyer.FirstName = request.FirstName;
            lawyer.LastName = request.LastName;
            lawyer.Email = request.Email;
            lawyer.PhoneNumber = request.PhoneNumber;
            lawyer.LicenseNumber = request.LicenseNumber;
            lawyer.Specialization = request.Specialization;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LawyerExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Lawyers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLawyer(int id)
        {
            var lawyer = await _context.Lawyers.Include(l => l.Cases).FirstOrDefaultAsync(l => l.Id == id);
            if (lawyer == null)
            {
                return NotFound();
            }

            // Check if lawyer has active cases
            if (lawyer.Cases.Any(c => c.Status == CaseStatus.Open || c.Status == CaseStatus.InProgress))
            {
                return BadRequest("Cannot delete lawyer with active cases. Please reassign or close all cases first.");
            }

            _context.Lawyers.Remove(lawyer);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LawyerExists(int id)
        {
            return _context.Lawyers.Any(e => e.Id == id);
        }
    }

    // Request DTOs
    public class CreateLawyerRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? LicenseNumber { get; set; }
        public string? Specialization { get; set; }
    }

    public class UpdateLawyerRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? LicenseNumber { get; set; }
        public string? Specialization { get; set; }
    }
}