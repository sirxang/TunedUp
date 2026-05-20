using System;
using System.Collections.Generic;
using System.Text;
using TunedUp.Core.Entities.Common;

namespace TunedUp.Core.Entities
{
    public class Tab : BaseAuditableEntity
    {
        public Guid SongId { get; set; }
        public Song Song { get; set; } = null!;

        public Guid UserId { get; set; }
        public AppUser User { get; set; } = null!;

        public Guid TuningId { get; set; }
        public Tuning Tuning { get; set; } = null!;

        public string Content { get; set; } = null!;

        public int Views { get; set; }
        public int Likes { get; set; }
    }
}
