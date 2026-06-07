using System;

namespace Core.Entities
{
    public class UserProfile
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string NationalCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Province { get; set; }
        public string City { get; set; }
        public DateTime? DateOfBirth { get; set; }
        
        public User User { get; set; }
    }
}
