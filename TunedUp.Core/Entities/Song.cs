using System;
using System.Collections.Generic;
using System.Text;
using TunedUp.Core.Entities.Common;

namespace TunedUp.Core.Entities
{
    public class Song:BaseAuditableEntity
    {
        public string Title { get; set; } = null!;

        public Guid ArtistId { get; set; }
        public Artist Artist { get; set; } = null!;

        public Guid GenreId { get; set; }
        public Genre Genre { get; set; } = null!;

        public int Difficulty { get; set; } // 1-5

        public ICollection<Tab> Tabs { get; set; } = new List<Tab>();
    }
}
