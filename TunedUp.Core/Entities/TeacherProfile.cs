using TunedUp.Core.Entities.Common;

namespace TunedUp.Core.Entities;

public class TeacherProfile : BaseAuditableEntity
{
    public Guid UserId { get; set; }
    public AppUser User { get; set; } = null!;

    // Identity info
    public string DisplayName { get; set; } = null!;
    public string? Bio { get; set; }
    public string? About { get; set; }

    // Professional info
    public string? Experience { get; set; }
    public string? Specialization { get; set; }
    public string? Country { get; set; }

    // Verification
    public bool IsVerified { get; set; } = false;
    public DateTime? VerifiedAt { get; set; }

    // Rating system
    public double Rating { get; set; } = 0;
    public int TotalReviews { get; set; } = 0;

    // Monetization (future)
    public decimal TotalEarnings { get; set; }

    // Content
    public ICollection<Course> Courses { get; set; } = new List<Course>();
    
}