using System;
using Hangfire;
using Application.Features.Campaigns;

namespace Application.Features.Jobs
{
    public class CampaignJobScheduler
    {
        public static void ScheduleAutoDraw(int campaignId, DateTime endDate)
        {
            var delay = endDate - DateTime.UtcNow;
            
            if (delay.TotalSeconds <= 0)
            {
                BackgroundJob.Enqueue<LotteryDrawingService>(service => service.ExecuteDrawAsync(campaignId));
            }
            else
            {
                BackgroundJob.Schedule<LotteryDrawingService>(
                    service => service.ExecuteDrawAsync(campaignId), 
                    delay);
            }
        }
    }
}
