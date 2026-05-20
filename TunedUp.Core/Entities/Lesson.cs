using TunedUp.Core.Entities.Common;

namespace TunedUp.Core.Entities;

public class Lesson : BaseAuditableEntity
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;

    public string VideoUrl { get; set; } = null!;
    public int DurationSeconds { get; set; }

    public int OrderIndex { get; set; }

    public bool IsFree { get; set; }

    public int Views { get; set; }

    public Guid CourseId { get; set; }
    public Course Course { get; set; } = null!;
}