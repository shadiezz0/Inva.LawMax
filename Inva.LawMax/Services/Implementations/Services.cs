using Microsoft.EntityFrameworkCore;
using Inva.LawMax.Data;
using Inva.LawMax.Entities;
using Inva.LawMax.Services.Interfaces;

namespace Inva.LawMax.Services.Implementations
{
    public class LawyerService : ILawyerService
    {
        private readonly LawMaxDbContext _context;

        public LawyerService(LawMaxDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Lawyer>> GetAllLawyersAsync()
        {
            return await _context.Lawyers
                .Include(l => l.Cases)
                .OrderBy(l => l.LastName)
                .ThenBy(l => l.FirstName)
                .ToListAsync();
        }

        public async Task<Lawyer?> GetLawyerByIdAsync(int id)
        {
            return await _context.Lawyers
                .Include(l => l.Cases)
                    .ThenInclude(c => c.Hearings)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<Lawyer> CreateLawyerAsync(Lawyer lawyer)
        {
            // Validate business rules
            await ValidateLawyerAsync(lawyer);

            lawyer.CreatedDate = DateTime.UtcNow;
            _context.Lawyers.Add(lawyer);
            await _context.SaveChangesAsync();
            return lawyer;
        }

        public async Task<Lawyer?> UpdateLawyerAsync(int id, Lawyer lawyer)
        {
            var existingLawyer = await _context.Lawyers.FindAsync(id);
            if (existingLawyer == null) return null;

            // Validate business rules
            await ValidateLawyerAsync(lawyer, id);

            existingLawyer.FirstName = lawyer.FirstName;
            existingLawyer.LastName = lawyer.LastName;
            existingLawyer.Email = lawyer.Email;
            existingLawyer.PhoneNumber = lawyer.PhoneNumber;
            existingLawyer.LicenseNumber = lawyer.LicenseNumber;
            existingLawyer.Specialization = lawyer.Specialization;

            await _context.SaveChangesAsync();
            return existingLawyer;
        }

        public async Task<bool> DeleteLawyerAsync(int id)
        {
            var lawyer = await _context.Lawyers
                .Include(l => l.Cases)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lawyer == null) return false;

            // Business rule: Cannot delete lawyer with active cases
            if (lawyer.Cases.Any(c => c.Status == CaseStatus.Open || c.Status == CaseStatus.InProgress))
            {
                throw new InvalidOperationException("Cannot delete lawyer with active cases. Please reassign or close all cases first.");
            }

            _context.Lawyers.Remove(lawyer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Case>> GetLawyerCasesAsync(int lawyerId)
        {
            return await _context.Cases
                .Where(c => c.LawyerId == lawyerId)
                .Include(c => c.Hearings)
                .OrderBy(c => c.StartDate)
                .ToListAsync();
        }

        private async Task ValidateLawyerAsync(Lawyer lawyer, int? excludeId = null)
        {
            // Check email uniqueness
            var emailExists = await _context.Lawyers
                .AnyAsync(l => l.Email == lawyer.Email && (excludeId == null || l.Id != excludeId));
            if (emailExists)
                throw new InvalidOperationException("A lawyer with this email already exists.");

            // Check license number uniqueness (if provided)
            if (!string.IsNullOrEmpty(lawyer.LicenseNumber))
            {
                var licenseExists = await _context.Lawyers
                    .AnyAsync(l => l.LicenseNumber == lawyer.LicenseNumber && (excludeId == null || l.Id != excludeId));
                if (licenseExists)
                    throw new InvalidOperationException("A lawyer with this license number already exists.");
            }
        }
    }

    public class CaseService : ICaseService
    {
        private readonly LawMaxDbContext _context;

        public CaseService(LawMaxDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Case>> GetAllCasesAsync()
        {
            return await _context.Cases
                .Include(c => c.Lawyer)
                .Include(c => c.Hearings)
                .OrderBy(c => c.StartDate)
                .ToListAsync();
        }

        public async Task<Case?> GetCaseByIdAsync(int id)
        {
            return await _context.Cases
                .Include(c => c.Lawyer)
                .Include(c => c.Hearings)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Case> CreateCaseAsync(Case caseEntity)
        {
            // Validate business rules
            await ValidateCaseAsync(caseEntity);

            _context.Cases.Add(caseEntity);
            await _context.SaveChangesAsync();
            return caseEntity;
        }

        public async Task<Case?> UpdateCaseAsync(int id, Case caseEntity)
        {
            var existingCase = await _context.Cases.FindAsync(id);
            if (existingCase == null) return null;

            // Validate business rules
            await ValidateCaseAsync(caseEntity, id);

            existingCase.CaseNumber = caseEntity.CaseNumber;
            existingCase.Title = caseEntity.Title;
            existingCase.Description = caseEntity.Description;
            existingCase.CaseType = caseEntity.CaseType;
            existingCase.Status = caseEntity.Status;
            existingCase.StartDate = caseEntity.StartDate;
            existingCase.EndDate = caseEntity.EndDate;
            existingCase.ClientName = caseEntity.ClientName;
            existingCase.ClientEmail = caseEntity.ClientEmail;
            existingCase.ClientPhone = caseEntity.ClientPhone;
            existingCase.LawyerId = caseEntity.LawyerId;

            await _context.SaveChangesAsync();
            return existingCase;
        }

        public async Task<bool> DeleteCaseAsync(int id)
        {
            var caseEntity = await _context.Cases
                .Include(c => c.Hearings)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (caseEntity == null) return false;

            // Delete associated hearings first
            _context.Hearings.RemoveRange(caseEntity.Hearings);
            _context.Cases.Remove(caseEntity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Case>> GetCasesByLawyerAsync(int lawyerId)
        {
            return await _context.Cases
                .Where(c => c.LawyerId == lawyerId)
                .Include(c => c.Hearings)
                .OrderBy(c => c.StartDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Case>> GetCasesByStatusAsync(CaseStatus status)
        {
            return await _context.Cases
                .Where(c => c.Status == status)
                .Include(c => c.Lawyer)
                .Include(c => c.Hearings)
                .OrderBy(c => c.StartDate)
                .ToListAsync();
        }

        private async Task ValidateCaseAsync(Case caseEntity, int? excludeId = null)
        {
            // Check case number uniqueness
            var caseNumberExists = await _context.Cases
                .AnyAsync(c => c.CaseNumber == caseEntity.CaseNumber && (excludeId == null || c.Id != excludeId));
            if (caseNumberExists)
                throw new InvalidOperationException("A case with this case number already exists.");

            // Verify lawyer exists
            var lawyerExists = await _context.Lawyers.AnyAsync(l => l.Id == caseEntity.LawyerId);
            if (!lawyerExists)
                throw new InvalidOperationException("The specified lawyer does not exist.");
        }
    }

    public class HearingService : IHearingService
    {
        private readonly LawMaxDbContext _context;

        public HearingService(LawMaxDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Hearing>> GetAllHearingsAsync()
        {
            return await _context.Hearings
                .Include(h => h.Case)
                    .ThenInclude(c => c.Lawyer)
                .OrderBy(h => h.ScheduledDate)
                .ToListAsync();
        }

        public async Task<Hearing?> GetHearingByIdAsync(int id)
        {
            return await _context.Hearings
                .Include(h => h.Case)
                    .ThenInclude(c => c.Lawyer)
                .FirstOrDefaultAsync(h => h.Id == id);
        }

        public async Task<Hearing> CreateHearingAsync(Hearing hearing)
        {
            // Validate business rules
            await ValidateHearingAsync(hearing);

            _context.Hearings.Add(hearing);
            await _context.SaveChangesAsync();
            return hearing;
        }

        public async Task<Hearing?> UpdateHearingAsync(int id, Hearing hearing)
        {
            var existingHearing = await _context.Hearings.FindAsync(id);
            if (existingHearing == null) return null;

            // Validate business rules
            await ValidateHearingAsync(hearing);

            existingHearing.Title = hearing.Title;
            existingHearing.Description = hearing.Description;
            existingHearing.HearingType = hearing.HearingType;
            existingHearing.Status = hearing.Status;
            existingHearing.ScheduledDate = hearing.ScheduledDate;
            existingHearing.ActualStartTime = hearing.ActualStartTime;
            existingHearing.ActualEndTime = hearing.ActualEndTime;
            existingHearing.Location = hearing.Location;
            existingHearing.Judge = hearing.Judge;
            existingHearing.Notes = hearing.Notes;
            existingHearing.CaseId = hearing.CaseId;

            await _context.SaveChangesAsync();
            return existingHearing;
        }

        public async Task<bool> DeleteHearingAsync(int id)
        {
            var hearing = await _context.Hearings.FindAsync(id);
            if (hearing == null) return false;

            _context.Hearings.Remove(hearing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Hearing>> GetHearingsByCaseAsync(int caseId)
        {
            return await _context.Hearings
                .Where(h => h.CaseId == caseId)
                .OrderBy(h => h.ScheduledDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Hearing>> GetUpcomingHearingsAsync()
        {
            return await _context.Hearings
                .Include(h => h.Case)
                    .ThenInclude(c => c.Lawyer)
                .Where(h => h.ScheduledDate > DateTime.UtcNow && h.Status == HearingStatus.Scheduled)
                .OrderBy(h => h.ScheduledDate)
                .Take(10)
                .ToListAsync();
        }

        private async Task ValidateHearingAsync(Hearing hearing)
        {
            // Verify case exists
            var caseExists = await _context.Cases.AnyAsync(c => c.Id == hearing.CaseId);
            if (!caseExists)
                throw new InvalidOperationException("The specified case does not exist.");

            // Business rule: Cannot schedule hearing in the past
            if (hearing.ScheduledDate < DateTime.UtcNow)
                throw new InvalidOperationException("Cannot schedule hearing in the past.");
        }
    }
}