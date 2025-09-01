using System.ComponentModel.DataAnnotations;

namespace Inva.LawMax.Entities
{
    public class Lawyer
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }
        
        [Required]
        [StringLength(100)]
        public string LastName { get; set; }
        
        [Required]
        [StringLength(200)]
        [EmailAddress]
        public string Email { get; set; }
        
        [StringLength(20)]
        public string PhoneNumber { get; set; }
        
        [StringLength(50)]
        public string LicenseNumber { get; set; }
        
        [StringLength(100)]
        public string Specialization { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        
        // Navigation property
        public virtual ICollection<Case> Cases { get; set; } = new List<Case>();
    }
}