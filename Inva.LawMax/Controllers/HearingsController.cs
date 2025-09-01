using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inva.LawMax.Data;
using Inva.LawMax.Entities;

namespace Inva.LawMax.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HearingsController : ControllerBase
    {
        private readonly LawMaxDbContext _context;

        public HearingsController(LawMaxDbContext context)
        {
            _context = context;
        }

        // GET: api/Hearings
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetHearings()
        {
            var hearings = await _context.Hearings
                .Include(h => h.Case)
                    .ThenInclude(c => c.Lawyer)
                .Select(h => new
                {
                    h.Id,
                    h.Title,
                    h.Description,
                    h.HearingType,
                    h.Status,
                    h.ScheduledDate,
                    h.ActualStartTime,
                    h.ActualEndTime,
                    h.Location,
                    h.Judge,
                    h.Notes,
                    Case = new
                    {
                        h.Case.Id,
                        h.Case.CaseNumber,
                        h.Case.Title,
                        h.Case.Status,
                        LawyerName = $"{h.Case.Lawyer.FirstName} {h.Case.Lawyer.LastName}"
                    }
                })
                .OrderBy(h => h.ScheduledDate)
                .ToListAsync();

            return Ok(hearings);
        }

        // GET: api/Hearings/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetHearing(int id)
        {
            var hearing = await _context.Hearings
                .Include(h => h.Case)
                    .ThenInclude(c => c.Lawyer)
                .Where(h => h.Id == id)
                .Select(h => new
                {
                    h.Id,
                    h.Title,
                    h.Description,
                    h.HearingType,
                    h.Status,
                    h.ScheduledDate,
                    h.ActualStartTime,
                    h.ActualEndTime,
                    h.Location,
                    h.Judge,
                    h.Notes,
                    h.CaseId,
                    Case = new
                    {
                        h.Case.Id,
                        h.Case.CaseNumber,
                        h.Case.Title,
                        h.Case.Description,
                        h.Case.Status,
                        h.Case.CaseType,
                        h.Case.ClientName,
                        Lawyer = new
                        {
                            h.Case.Lawyer.Id,
                            h.Case.Lawyer.FirstName,
                            h.Case.Lawyer.LastName,
                            FullName = $"{h.Case.Lawyer.FirstName} {h.Case.Lawyer.LastName}",
                            h.Case.Lawyer.Email,
                            h.Case.Lawyer.Specialization
                        }
                    }
                })
                .FirstOrDefaultAsync();

            if (hearing == null)
            {
                return NotFound();
            }

            return Ok(hearing);
        }

        // POST: api/Hearings
        [HttpPost]
        public async Task<ActionResult<Hearing>> PostHearing(CreateHearingRequest request)
        {
            // Verify case exists
            if (!await _context.Cases.AnyAsync(c => c.Id == request.CaseId))
            {
                return BadRequest("The specified case does not exist.");
            }

            var hearing = new Hearing
            {
                Title = request.Title,
                Description = request.Description,
                HearingType = request.HearingType,
                Status = request.Status,
                ScheduledDate = request.ScheduledDate,
                Location = request.Location,
                Judge = request.Judge,
                Notes = request.Notes,
                CaseId = request.CaseId
            };

            _context.Hearings.Add(hearing);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetHearing), new { id = hearing.Id }, hearing);
        }

        // PUT: api/Hearings/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHearing(int id, UpdateHearingRequest request)
        {
            var hearing = await _context.Hearings.FindAsync(id);
            if (hearing == null)
            {
                return NotFound();
            }

            // Verify case exists
            if (!await _context.Cases.AnyAsync(c => c.Id == request.CaseId))
            {
                return BadRequest("The specified case does not exist.");
            }

            hearing.Title = request.Title;
            hearing.Description = request.Description;
            hearing.HearingType = request.HearingType;
            hearing.Status = request.Status;
            hearing.ScheduledDate = request.ScheduledDate;
            hearing.ActualStartTime = request.ActualStartTime;
            hearing.ActualEndTime = request.ActualEndTime;
            hearing.Location = request.Location;
            hearing.Judge = request.Judge;
            hearing.Notes = request.Notes;
            hearing.CaseId = request.CaseId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HearingExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Hearings/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHearing(int id)
        {
            var hearing = await _context.Hearings.FindAsync(id);
            if (hearing == null)
            {
                return NotFound();
            }

            _context.Hearings.Remove(hearing);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Hearings/by-case/{caseId}
        [HttpGet("by-case/{caseId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetHearingsByCase(int caseId)
        {
            var hearings = await _context.Hearings
                .Where(h => h.CaseId == caseId)
                .Select(h => new
                {
                    h.Id,
                    h.Title,
                    h.HearingType,
                    h.Status,
                    h.ScheduledDate,
                    h.Location,
                    h.Judge
                })
                .OrderBy(h => h.ScheduledDate)
                .ToListAsync();

            return Ok(hearings);
        }

        // GET: api/Hearings/upcoming
        [HttpGet("upcoming")]
        public async Task<ActionResult<IEnumerable<object>>> GetUpcomingHearings()
        {
            var upcomingHearings = await _context.Hearings
                .Include(h => h.Case)
                    .ThenInclude(c => c.Lawyer)
                .Where(h => h.ScheduledDate > DateTime.UtcNow && h.Status == HearingStatus.Scheduled)
                .Select(h => new
                {
                    h.Id,
                    h.Title,
                    h.HearingType,
                    h.ScheduledDate,
                    h.Location,
                    h.Judge,
                    Case = new
                    {
                        h.Case.CaseNumber,
                        h.Case.Title,
                        LawyerName = $"{h.Case.Lawyer.FirstName} {h.Case.Lawyer.LastName}"
                    }
                })
                .OrderBy(h => h.ScheduledDate)
                .Take(10)
                .ToListAsync();

            return Ok(upcomingHearings);
        }

        private bool HearingExists(int id)
        {
            return _context.Hearings.Any(e => e.Id == id);
        }
    }

    // Request DTOs
    public class CreateHearingRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public HearingType HearingType { get; set; }
        public HearingStatus Status { get; set; } = HearingStatus.Scheduled;
        public DateTime ScheduledDate { get; set; }
        public string? Location { get; set; }
        public string? Judge { get; set; }
        public string? Notes { get; set; }
        public int CaseId { get; set; }
    }

    public class UpdateHearingRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public HearingType HearingType { get; set; }
        public HearingStatus Status { get; set; }
        public DateTime ScheduledDate { get; set; }
        public DateTime? ActualStartTime { get; set; }
        public DateTime? ActualEndTime { get; set; }
        public string? Location { get; set; }
        public string? Judge { get; set; }
        public string? Notes { get; set; }
        public int CaseId { get; set; }
    }
}