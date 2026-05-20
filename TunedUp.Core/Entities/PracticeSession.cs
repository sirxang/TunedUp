using TunedUp.Core.Entities.Common;

namespace TunedUp.Core.Entities;

public class PracticeSession : BaseAuditableEntity
{
    public Guid UserId { get; set; }
    public AppUser User { get; set; } = null!;

    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }

    public int DurationMinutes { get; set; }

    public string PracticeType { get; set; } = null!;

    public int? BPM { get; set; }
    public int? AccuracyPercent { get; set; }

    public string? Notes { get; set; }


    public string ExerciseName { get; set; }
    public int Score { get; set; }
}