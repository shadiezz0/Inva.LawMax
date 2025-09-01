using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inva.LawMax.Data;

namespace Inva.LawMax.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly LawMaxDbContext _context;

        public TestController(LawMaxDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var lawyerCount = await _context.Lawyers.CountAsync();
            var caseCount = await _context.Cases.CountAsync();
            var hearingCount = await _context.Hearings.CountAsync();

            return Ok(new { LawyerCount = lawyerCount, CaseCount = caseCount, HearingCount = hearingCount });
        }
    }
}