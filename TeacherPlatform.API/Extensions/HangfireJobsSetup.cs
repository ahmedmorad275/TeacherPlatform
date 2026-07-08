using Hangfire;
using TeacherPlatform.Application.Interfaces.Services;

namespace TeacherPlatform.API.Extensions
{
    public static class HangfireJobsSetup
    {
        public static void RegisterRecurringJobs(this IApplicationBuilder app)
        {
            RecurringJob.AddOrUpdate<ISessionService>(
                "generate-tomorrow-sessions",
                service => service.GenerateSessionsForTomorrowAsync(),
                "0 22 * * *"
            );
        }
    }
}