using System;
using System.Collections.Generic;
using System.Text;
using TunedUp.Core.Entities.Common;

namespace TunedUp.Core.Entities
{
    public class FavoriteSong : BaseAuditableEntity
    {
        public Guid UserId { get; set; }
        public AppUser User { get; set; } = null!;

        public Guid SongId { get; set; }
        public Song Song { get; set; } = null!;

        
    }
}
