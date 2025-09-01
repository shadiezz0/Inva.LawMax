using System.ComponentModel.DataAnnotations;
using Inva.LawMax.Entities;

namespace Inva.LawMax.DTOs
{
    public class LawyerDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string LicenseNumber { get; set; }
        public string Specialization { get; set; }
        public DateTime CreatedDate { get; set; }
        public string FullName => $"{FirstName} {LastName}";
    }

    public class CreateLawyerDto
    {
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
    }

    public class UpdateLawyerDto
    {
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
    }
}