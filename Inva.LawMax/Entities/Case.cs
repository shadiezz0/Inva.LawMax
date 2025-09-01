using System.ComponentModel.DataAnnotations;

namespace Inva.LawMax.Entities
{
    public enum CaseStatus
    {
        Open,
        InProgress,
        Closed,
        Suspended
    }

    public enum CaseType
    {
        Criminal,
        Civil,
        Corporate,
        Family,
        Immigration,
        Intellectual_Property,
        Personal_Injury,
        Real_Estate
    }

    public class Case
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(20)]
        public string CaseNumber { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; }
        
        [StringLength(1000)]
        public string Description { get; set; }
        
        public CaseType CaseType { get; set; }
        
        public CaseStatus Status { get; set; } = CaseStatus.Open;
        
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? EndDate { get; set; }
        
        [StringLength(200)]
        public string ClientName { get; set; }
        
        [StringLength(200)]
        [EmailAddress]
        public string ClientEmail { get; set; }
        
        [StringLength(20)]
        public string ClientPhone { get; set; }
        
        // Foreign Keys
        public int LawyerId { get; set; }
        
        // Navigation properties
        public virtual Lawyer Lawyer { get; set; }
        public virtual ICollection<Hearing> Hearings { get; set; } = new List<Hearing>();
    }
}