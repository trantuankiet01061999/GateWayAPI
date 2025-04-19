using Aqua.Fac.Gateway.API.Jobs;
using Aqua.Fac.Gateway.Core.Services;
using Aqua.Fac.Gateway.SharedKernel.Common;
using Microsoft.AspNetCore.Components;
using Quartz;

namespace Aqua.Fac.Gateway.API
{
    public static class Configure
    {
        public static IServiceCollection AddInjection(this IServiceCollection services)
        {
            services.AddScoped<IFaceMachineInfoService, FaceMachineInfoService>();
            services.AddScoped<IUserAttendanceService, UserAttendanceService>();
            services.AddScoped<IDataSynchronizationService, DataSynchronizationService>();
            services.AddScoped<IConfigurationService, ConfigurationService>();
            services.AddScoped<ITA_TimeLogService, TA_TimeLogService>();
            services.AddScoped<IScanHistoryService, ScanHistoryService>();
            return services;
        }

        private static List<string> _cronSchedules = [];

        public static IServiceCollection AddQuartz(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddQuartz(q =>
            {
                // Thêm Job
                var jobKey = new JobKey("SyncAttendanceDataJob");
                q.AddJob<SyncDataJob>(opts => opts.WithIdentity(jobKey));

                // Lấy danh sách giờ chạy job từ appsettings.json
                _cronSchedules = configuration.GetSection("JobSchedules:SyncAttendanceDataJob").Get<List<string>>() ?? [];

                // Thêm Trigger để chạy vào các giờ cụ thể trong ngày
                foreach (var schedule in _cronSchedules)
                {
                    q.AddTrigger(opts => opts
                        .ForJob(jobKey)
                        .WithIdentity($"SyncAttendanceDataJob-trigger-{schedule}")
                        .WithCronSchedule(schedule));
                }

                // Tạo Trigger 10 phút chạy một lần
                //q.AddTrigger(opts => opts
                //    .ForJob(jobKey)
                //    .WithIdentity("SyncAttendanceDataJob-trigger-10min")
                //    .WithSimpleSchedule(x => x
                //        .WithInterval(TimeSpan.FromMinutes(10))
                //        .RepeatForever()));

                //q.AddTrigger(opts => opts
                //        .ForJob(jobKey)
                //        .WithIdentity($"SyncAttendanceDataJob-trigger-12AM")
                //        .WithCronSchedule("0 47 13 * * ?"));
            });

            services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);
            return services;
        }
    }
}
