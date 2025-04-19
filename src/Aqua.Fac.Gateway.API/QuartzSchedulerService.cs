using Quartz.Impl.Matchers;
using Quartz;
using Aqua.Fac.Gateway.API.Jobs;

namespace Aqua.Fac.Gateway.API
{
    public class QuartzSchedulerService
    {
        private readonly ISchedulerFactory _schedulerFactory;
        private readonly IConfiguration _configuration;
        private static List<string> _cronSchedules = new List<string>();
        private const string JobKeyName = "SyncAttendanceDataJob";
        private const string TriggerKeyPrefix = "SyncAttendanceDataJob-trigger-";

        public QuartzSchedulerService(ISchedulerFactory schedulerFactory, IConfiguration configuration)
        {
            _schedulerFactory = schedulerFactory;
            _configuration = configuration;
            LoadCronSchedules(); // Tải lịch trình ban đầu khi service được tạo
        }

        

        public async Task RescheduleJob()
        {
            var scheduler = await _schedulerFactory.GetScheduler();

            // Dừng scheduler (nếu nó đang chạy)
            if (scheduler.IsStarted)
            {
                await scheduler.Shutdown();
            }

            // Lấy JobKey
            var jobKey = new JobKey(JobKeyName);

            // Lấy danh sách tất cả các trigger liên quan đến job này
            var existingTriggerKeys = await scheduler.GetTriggerKeys(GroupMatcher<TriggerKey>.GroupEquals(jobKey.Group));
            foreach (var triggerKey in existingTriggerKeys.Where(t => t.Name.StartsWith(TriggerKeyPrefix)))
            {
                await scheduler.UnscheduleJob(triggerKey); // Hủy bỏ trigger
            }

            // Tải lại lịch trình từ cấu hình
            LoadCronSchedules();

            // Thêm các trigger mới
            foreach (var schedule in _cronSchedules)
            {
                var triggerKey = new TriggerKey($"{TriggerKeyPrefix}{schedule}");
                var trigger = TriggerBuilder.Create()
                    .WithIdentity(triggerKey)
                    .ForJob(jobKey)
                    .WithCronSchedule(schedule)
                    .Build();

                await scheduler.ScheduleJob(trigger);
            }

            // Khởi động lại scheduler
            await scheduler.Start();
        }

        private void LoadCronSchedules()
        {
            _cronSchedules = _configuration.GetSection("JobSchedules:SyncAttendanceDataJob").Get<List<string>>() ?? [""];
        }
    }

    public static class QuartzExtensions
    {
        private static List<string> _cronSchedules = new List<string>();

        public static IServiceCollection AddQuartzWithRescheduling(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddQuartz(q =>
            {
                // Thêm Job
                var jobKey = new JobKey("SyncAttendanceDataJob");
                q.AddJob<SyncDataJob>(opts => opts.WithIdentity(jobKey));
            });

            services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

            // Đăng ký service quản lý lịch trình
            services.AddSingleton<QuartzSchedulerService>();

            return services;
        }

        // Phương thức này có thể được gọi khi cấu hình thay đổi
        public static async Task UpdateJobSchedules(this IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var schedulerService = scope.ServiceProvider.GetRequiredService<QuartzSchedulerService>();
                await schedulerService.RescheduleJob();
            }
        }
    }
}
