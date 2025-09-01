using System.ComponentModel.DataAnnotations;

namespace Inva.LawMax.Entities
{
    public enum HearingType
    {
        Initial,
        Pretrial,
        Trial,
        Appeal,
        Mediation,
        Arbitration,
        Settlement
    }

    public enum HearingStatus
    {
        Scheduled,
        InProgress,
        Completed,
        Postponed,
        Cancelled
    }

    public class Hearing
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; }
        
        [StringLength(1000)]
        public string Description { get; set; }
        
        public HearingType HearingType { get; set; }
        
        public HearingStatus Status { get; set; } = HearingStatus.Scheduled;
        
        public DateTime ScheduledDate { get; set; }
        
        public DateTime? ActualStartTime { get; set; }
        
        public DateTime? ActualEndTime { get; set; }
        
        [StringLength(200)]
        public string Location { get; set; }
        
        [StringLength(100)]
        public string Judge { get; set; }
        
        [StringLength(1000)]
        public string Notes { get; set; }
        
        // Foreign Keys
        public int CaseId { get; set; }
        
        // Navigation properties
        public virtual Case Case { get; set; }
    }
}