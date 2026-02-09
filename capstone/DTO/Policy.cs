using System.ComponentModel.DataAnnotations;

namespace capstone.DTO
{   
public class PolicyCreateRequest
{
    [Key]
    [Required (ErrorMessage = "Policy name is required.")]
    [StringLength(100, ErrorMessage = "Policy name cannot exceed 100 characters.")]
    public string Name { get; set; }

    [Required (ErrorMessage = "Policy amount is required.")]
    [Range(100, 100000, ErrorMessage = "Policy amount must be a non-negative integer.")]
    public int PremiumAmount { get; set; }

    [Required (ErrorMessage = "Policy description is required.")]
    [StringLength(500, ErrorMessage = "Policy description cannot exceed 500 characters.")]
    public string Description { get; set; }

    [Required (ErrorMessage = "Policy is active is required.")]
    public bool IsActive { get; set; }
}
public class PolicyUpdateRequest
{
    [Key]
    [Required (ErrorMessage = "Policy name is required.")]
    [StringLength(100, ErrorMessage = "Policy name cannot exceed 100 characters.")]
    public string Name { get; set; }

    [Required (ErrorMessage = "Policy amount is required.")]
    [Range(100, 100000, ErrorMessage = "Policy amount must be a non-negative integer.")]
    public int PremiumAmount { get; set; }

    [Required (ErrorMessage = "Policy description is required.")]
    [StringLength(500, ErrorMessage = "Policy description cannot exceed 500 characters.")]
    public string Description { get; set; }

    [Required (ErrorMessage = "Policy is active is required.")]
    public bool IsActive { get; set; }
}
}