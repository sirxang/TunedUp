using System;
using System.Collections.Generic;
using System.Text;
using TunedUp.Core.Entities.Common;

namespace TunedUp.Core.Entities
{
    public class Tuning : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Notes { get; set; } = "E A D G B E";
    }
}
