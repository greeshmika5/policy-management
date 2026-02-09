using System.ComponentModel.DataAnnotations;

namespace capstone.DTO
{
    public class Enrollment
    {
        [Required(ErrorMessage = "UserId is required.")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "PolicyId is required.")]
        public int PolicyId { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        [RegularExpression("Pending|Approved|Rejected", ErrorMessage = "Status must be 'Pending', 'Approved', or 'Rejected'.")]
        public string Status { get; set; }

        [Required(ErrorMessage = "RequestedAt is required.")]
        public DateTime RequestedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }

    }
    
    public class EnrollmentRequest
    {
        [Required(ErrorMessage = "UserId is required.")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "PolicyId is required.")]
        public int PolicyId { get; set; }
    }
} 

