using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace capstone.Entities
{
    [Table("policy_enrollments")]
    public class PolicyEnrollment
    {
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }
    public Users User { get; set; } = null!;

    [Column("policy_id")]
    public int PolicyId { get; set; }
    public Policy Policy { get; set; } = null!;

    [Column("status")]
    public string Status { get; set; } = "Pending";  // Pending, Approved, Rejected

    [Column("requested_at")]
    public DateTime RequestedAt { get; set; }

    [Column("approved_at")]
    public DateTime? ApprovedAt { get; set; }

    [Column("approved_by")]
    public int? ApprovedBy { get; set; }
    }
}