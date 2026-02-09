using System.Diagnostics.Eventing.Reader;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace capstone.Entities
{
    [Table("Policy")]
    public class Policy
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Required (ErrorMessage = "Policy name is required.")]
        [StringLength(100, ErrorMessage = "Policy name cannot exceed 100 characters.")]
        [Column("policy_name")]
        public string Name { get; set; }

        [Required (ErrorMessage = "Policy amount is required.")]
        [Range(100, 100000, ErrorMessage = "Policy amount must be a non-negative integer.")]
        [Column("premium_amount")]
        public int PremiumAmount { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }
        
        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}