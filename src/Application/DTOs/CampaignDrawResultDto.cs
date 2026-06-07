namespace Application.DTOs
{
    public class CampaignDrawResultDto
    {
        public int CampaignId { get; set; }
        public int TotalRegistrations { get; set; }
        public int WinnersCount { get; set; }
        public bool IsSuccess { get; set; }
    }
}
