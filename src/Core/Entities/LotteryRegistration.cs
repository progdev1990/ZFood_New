using System;

namespace Core.Entities
{
    public class LotteryRegistration
    {
        public int Id { get; set; }
        public int CampaignId { get; set; }
        public int UserId { get; set; }
        public DateTime RegisteredAt { get; set; }
        public bool IsWinned { get; set; }
        
        public User User { get; set; }
        public LotteryCampaign Campaign { get; set; }
    }
}
