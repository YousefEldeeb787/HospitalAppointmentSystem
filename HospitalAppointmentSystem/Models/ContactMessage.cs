using System.ComponentModel.DataAnnotations;

namespace HospitalAppointmentSystem.Models
{
    public class ContactMessage
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        [Required]
        public string Message { get; set; }

        public bool IsExistingPatient { get; set; } // auto-detect based on phone number
    }
}
