using System;
using System.Collections.Generic;
using Core.Enums;

namespace Core.Entities
{
    public class LotteryCampaign
    {
        public int Id { get; set; }
        public string Title { get; set; }
        
        public DateTime RegistrationStartDate { get; set; }
        public DateTime RegistrationEndDate { get; set; }
        
        public DateTime CompletionDeadline { get; set; }
        public DateTime FoodDeliveryDate { get; set; }
        
        public int TotalWinnersCount { get; set; }
        public CampaignDrawType DrawType { get; set; }
        public CampaignStatus Status { get; set; }
        
        public ICollection<LotteryRegistration> Registrations { get; set; }
    }
}
