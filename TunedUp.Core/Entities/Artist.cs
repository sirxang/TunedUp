using System;
using System.Collections.Generic;
using System.Text;
using TunedUp.Core.Entities.Common;

namespace TunedUp.Core.Entities
{
    public class Artist: BaseAuditableEntity
    {
        public string Name { get; set; } = null!;
        public string? Country { get; set; }

        public ICollection<Song> Songs { get; set; } = new List<Song>();
    }
}
