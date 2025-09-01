using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inva.LawMax.Data;
using Inva.LawMax.Entities;

namespace Inva.LawMax.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CasesController : ControllerBase
    {
        private readonly LawMaxDbContext _context;

        public CasesController(LawMaxDbContext context)
        {
            _context = context;
        }

        // GET: api/Cases
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetCases()
        {
            var cases = await _context.Cases
                .Include(c => c.Lawyer)
                .Include(c => c.Hearings)
                .Select(c => new
                {
                    c.Id,
                    c.CaseNumber,
                    c.Title,
                    c.Description,
                    c.CaseType,
                    c.Status,
                    c.StartDate,
                    c.EndDate,
                    c.ClientName,
                    c.ClientEmail,
                    c.ClientPhone,
                    LawyerName = $"{c.Lawyer.FirstName} {c.Lawyer.LastName}",
                    c.LawyerId,
                    HearingCount = c.Hearings.Count(),
                    NextHearing = c.Hearings
                        .Where(h => h.ScheduledDate > DateTime.UtcNow && h.Status == HearingStatus.Scheduled)
                        .OrderBy(h => h.ScheduledDate)
                        .Select(h => new { h.Title, h.ScheduledDate, h.Location })
                        .FirstOrDefault()
                })
                .ToListAsync();

            return Ok(cases);
        }

        // GET: api/Cases/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetCase(int id)
        {
            var caseEntity = await _context.Cases
                .Include(c => c.Lawyer)
                .Include(c => c.Hearings)
                .Where(c => c.Id == id)
                .Select(c => new
                {
                    c.Id,
                    c.CaseNumber,
                    c.Title,
                    c.Description,
                    c.CaseType,
                    c.Status,
                    c.StartDate,
                    c.EndDate,
                    c.ClientName,
                    c.ClientEmail,
                    c.ClientPhone,
                    Lawyer = new
                    {
                        c.Lawyer.Id,
                        c.Lawyer.FirstName,
                        c.Lawyer.LastName,
                        FullName = $"{c.Lawyer.FirstName} {c.Lawyer.LastName}",
                        c.Lawyer.Email,
                        c.Lawyer.Specialization
                    },
                    Hearings = c.Hearings.OrderBy(h => h.ScheduledDate).Select(h => new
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
                        h.Notes
                    })
                })
                .FirstOrDefaultAsync();

            if (caseEntity == null)
            {
                return NotFound();
            }

            return Ok(caseEntity);
        }

        // POST: api/Cases
        [HttpPost]
        public async Task<ActionResult<Case>> PostCase(CreateCaseRequest request)
        {
            // Check if case number already exists
            if (await _context.Cases.AnyAsync(c => c.CaseNumber == request.CaseNumber))
            {
                return BadRequest("A case with this case number already exists.");
            }

            // Verify lawyer exists
            if (!await _context.Lawyers.AnyAsync(l => l.Id == request.LawyerId))
            {
                return BadRequest("The specified lawyer does not exist.");
            }

            var caseEntity = new Case
            {
                CaseNumber = request.CaseNumber,
                Title = request.Title,
                Description = request.Description,
                CaseType = request.CaseType,
                Status = request.Status,
                StartDate = request.StartDate,
                ClientName = request.ClientName,
                ClientEmail = request.ClientEmail,
                ClientPhone = request.ClientPhone,
                LawyerId = request.LawyerId
            };

            _context.Cases.Add(caseEntity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCase), new { id = caseEntity.Id }, caseEntity);
        }

        // PUT: api/Cases/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCase(int id, UpdateCaseRequest request)
        {
            var caseEntity = await _context.Cases.FindAsync(id);
            if (caseEntity == null)
            {
                return NotFound();
            }

            // Check if case number already exists for other cases
            if (await _context.Cases.AnyAsync(c => c.CaseNumber == request.CaseNumber && c.Id != id))
            {
                return BadRequest("A case with this case number already exists.");
            }

            // Verify lawyer exists
            if (!await _context.Lawyers.AnyAsync(l => l.Id == request.LawyerId))
            {
                return BadRequest("The specified lawyer does not exist.");
            }

            caseEntity.CaseNumber = request.CaseNumber;
            caseEntity.Title = request.Title;
            caseEntity.Description = request.Description;
            caseEntity.CaseType = request.CaseType;
            caseEntity.Status = request.Status;
            caseEntity.StartDate = request.StartDate;
            caseEntity.EndDate = request.EndDate;
            caseEntity.ClientName = request.ClientName;
            caseEntity.ClientEmail = request.ClientEmail;
            caseEntity.ClientPhone = request.ClientPhone;
            caseEntity.LawyerId = request.LawyerId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CaseExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Cases/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCase(int id)
        {
            var caseEntity = await _context.Cases.Include(c => c.Hearings).FirstOrDefaultAsync(c => c.Id == id);
            if (caseEntity == null)
            {
                return NotFound();
            }

            // Delete associated hearings first
            _context.Hearings.RemoveRange(caseEntity.Hearings);
            _context.Cases.Remove(caseEntity);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Cases/by-lawyer/{lawyerId}
        [HttpGet("by-lawyer/{lawyerId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetCasesByLawyer(int lawyerId)
        {
            var cases = await _context.Cases
                .Where(c => c.LawyerId == lawyerId)
                .Include(c => c.Hearings)
                .Select(c => new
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
                .ToListAsync();

            return Ok(cases);
        }

        private bool CaseExists(int id)
        {
            return _context.Cases.Any(e => e.Id == id);
        }
    }

    // Request DTOs
    public class CreateCaseRequest
    {
        public string CaseNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public CaseType CaseType { get; set; }
        public CaseStatus Status { get; set; } = CaseStatus.Open;
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public string? ClientName { get; set; }
        public string? ClientEmail { get; set; }
        public string? ClientPhone { get; set; }
        public int LawyerId { get; set; }
    }

    public class UpdateCaseRequest
    {
        public string CaseNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public CaseType CaseType { get; set; }
        public CaseStatus Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? ClientName { get; set; }
        public string? ClientEmail { get; set; }
        public string? ClientPhone { get; set; }
        public int LawyerId { get; set; }
    }
}