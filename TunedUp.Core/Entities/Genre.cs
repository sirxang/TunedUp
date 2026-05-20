using System;
using System.Collections.Generic;
using System.Text;
using TunedUp.Core.Entities.Common;

namespace TunedUp.Core.Entities
{
    public class Genre :BaseEntity
    {
        public string Name { get; set; } = null!;

        public ICollection<Song> Songs { get; set; } = new List<Song>();
    }
}
