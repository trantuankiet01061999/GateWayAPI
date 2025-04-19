using Aqua.Fac.Gateway.Core.Services;
using Quartz;

namespace Aqua.Fac.Gateway.API.Jobs
{
    public class SyncDataJob : IJob
    {
        private readonly IDataSynchronizationService _dataSynchronizationService;
        public SyncDataJob(IDataSynchronizationService dataSynchronizationService)
        {
            _dataSynchronizationService = dataSynchronizationService;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            await _dataSynchronizationService.SynchronizeData();
        }
    }
}
