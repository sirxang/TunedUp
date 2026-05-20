using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using TunedUp.Core.Entities.Common;

namespace TunedUp.Core.Entities
{
    public class AppUser : IdentityUser<Guid>
    {
        public string? AvatarUrl { get; set; }
        public string SkillLevel { get; set; } = "Beginner";

        public bool IsTeacherApproved { get; set; } = false;

        public TeacherProfile? TeacherProfile { get; set; }

        public ICollection<FavoriteSong> FavoriteSongs { get; set; } = new List<FavoriteSong>();
        public ICollection<PracticeSession> PracticeSessions { get; set; } = new List<PracticeSession>();
        public ICollection<Tab> Tabs { get; set; } = new List<Tab>();
    }
}
