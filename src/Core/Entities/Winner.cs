using System;

namespace Core.Entities
{
    public class Winner
    {
        public int Id { get; set; }
        public int CampaignId { get; set; }
        public int RegistrationId { get; set; }
        
        public string NationalCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        
        public bool IsMainWinner { get; set; }
        public DateTime CooldownEndDate { get; set; }
        
        public bool IsVoucherDelivered { get; set; }
        public bool IsFoodDelivered { get; set; }
        
        public LotteryCampaign Campaign { get; set; }
        public LotteryRegistration Registration { get; set; }
    }
}
