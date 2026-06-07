using System;
using System.Collections.Generic;

namespace Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Mobile { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }
        
        public UserProfile Profile { get; set; }
        public ICollection<LotteryRegistration> Registrations { get; set; }
    }
}
