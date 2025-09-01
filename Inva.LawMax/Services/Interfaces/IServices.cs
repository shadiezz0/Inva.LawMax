using Inva.LawMax.Entities;

namespace Inva.LawMax.Services.Interfaces
{
    public interface ILawyerService
    {
        Task<IEnumerable<Lawyer>> GetAllLawyersAsync();
        Task<Lawyer?> GetLawyerByIdAsync(int id);
        Task<Lawyer> CreateLawyerAsync(Lawyer lawyer);
        Task<Lawyer?> UpdateLawyerAsync(int id, Lawyer lawyer);
        Task<bool> DeleteLawyerAsync(int id);
        Task<IEnumerable<Case>> GetLawyerCasesAsync(int lawyerId);
    }

    public interface ICaseService
    {
        Task<IEnumerable<Case>> GetAllCasesAsync();
        Task<Case?> GetCaseByIdAsync(int id);
        Task<Case> CreateCaseAsync(Case caseEntity);
        Task<Case?> UpdateCaseAsync(int id, Case caseEntity);
        Task<bool> DeleteCaseAsync(int id);
        Task<IEnumerable<Case>> GetCasesByLawyerAsync(int lawyerId);
        Task<IEnumerable<Case>> GetCasesByStatusAsync(CaseStatus status);
    }

    public interface IHearingService
    {
        Task<IEnumerable<Hearing>> GetAllHearingsAsync();
        Task<Hearing?> GetHearingByIdAsync(int id);
        Task<Hearing> CreateHearingAsync(Hearing hearing);
        Task<Hearing?> UpdateHearingAsync(int id, Hearing hearing);
        Task<bool> DeleteHearingAsync(int id);
        Task<IEnumerable<Hearing>> GetHearingsByCaseAsync(int caseId);
        Task<IEnumerable<Hearing>> GetUpcomingHearingsAsync();
    }
}