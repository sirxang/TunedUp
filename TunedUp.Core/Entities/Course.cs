using TunedUp.Core.Entities.Common;

namespace TunedUp.Core.Entities;

public class Course : BaseAuditableEntity
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string? ThumbnailUrl { get; set; }

    public Guid TeacherProfileId { get; set; }
    public TeacherProfile TeacherProfile { get; set; } = null!;

    public decimal Price { get; set; }
    public bool IsFree { get; set; }

    public string Level { get; set; } = "Beginner";
    public string Category { get; set; } = "Guitar";

    public double Rating { get; set; }
    public int TotalStudents { get; set; }

    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}