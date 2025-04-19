using Aqua.Fac.Gateway.SharedKernel.Common;
using Aqua.Fac.Gateway.SharedKernel.Entities;
using Aqua.Fac.Gateway.SharedKernel.Entities.cosmo;
using Microsoft.Extensions.Configuration;
using Mysqlx.Session;
using MySqlX.XDevAPI.Common;

namespace Aqua.Fac.Gateway.Core.Services
{
    public interface IDataSynchronizationService
    {
        Task SynchronizeData();
    }
    public class DataSynchronizationService : IDataSynchronizationService
    {
        private readonly IConfiguration _configuration;
        private readonly ITA_TimeLogService _TimeLogService;
        private readonly IConfigurationService _ConfigurationService;
        private readonly IUserAttendanceService _UserAttendanceService;
        private readonly IFaceMachineInfoService _faceMachineInfoService;

        public DataSynchronizationService(
            IConfiguration configuration,
            ITA_TimeLogService TimeLogService,
            IConfigurationService configurationService,
            IUserAttendanceService UserAttendanceService,
            IFaceMachineInfoService faceMachineInfoService)
        {
            _configuration = configuration;
            _TimeLogService = TimeLogService;
            _ConfigurationService = configurationService;
            _UserAttendanceService = UserAttendanceService;
            _faceMachineInfoService = faceMachineInfoService;
        }

        /// <summary>
        /// Synchronizes data between different services and updates the last sync time.
        /// </summary>
        public async Task SynchronizeData()
        {
            var configuration = await _ConfigurationService.GetConfig(CurrencyConstant.CONFIG_EVENTTYPE_LASTSYNCTIME);
            DateTime currentSyncTime = DateTime.Now;
            try
            {
                if (configuration?.time_last_sync != null)
                {
                    var result = await ProcessTimeLogs((DateTime)configuration.time_last_sync);
                    
                    await ProcessFaceMachineInfo((DateTime)configuration.time_last_sync);

                    // Update the last sync time
                    if (result)
                    {
                        configuration.time_last_sync = currentSyncTime;
                        await _ConfigurationService.UpdateConfig(CurrencyConstant.CONFIG_EVENTTYPE_LASTSYNCTIME, configuration);
                    }
                }
                else
                {
                    await _ConfigurationService.UpdateConfig(CurrencyConstant.CONFIG_EVENTTYPE_LASTSYNCTIME, new tbl_configuration { time_last_sync = currentSyncTime });
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private async Task<bool> ProcessTimeLogs(DateTime lastSyncTime)
        {
            var timeLogs = await _TimeLogService.GetTimeLogsByTime(lastSyncTime);
            if (timeLogs?.Count > 0)
            {
                var attendance = timeLogs.ConvertAll(x => new tbl_user_attendance
                {
                    user_attendance_id = CommonHelper.GeneratePerformanceId(),
                    user_code = GetFormattedUserCode(x.EmployeeCode),
                    face_time = x.Time,
                    gate_id = x.MachineSerial,
                    status = false,
                });
                // Add attendance to the database
                var result = await _UserAttendanceService.AddAttendanceAsync(attendance);
                return result;
            }
            return true;
        }

        private string GetFormattedUserCode(string employeeCode)
        {
            if (employeeCode.Length > 5)
            {
                return employeeCode;
            }
            
            if (int.TryParse(employeeCode, out int parsedCode))
            {
                return "C" + parsedCode.ToString("D5");
            }

            return employeeCode;
        }

        private async Task ProcessFaceMachineInfo(DateTime lastSyncTime)
        {
            var listAttendance = await _UserAttendanceService.GetListAttendanceAsync(lastSyncTime);
            if (listAttendance.Count > 0)
            {
                var faceInfo = listAttendance.Select(x => new base_face_machine_info
                {
                    UserCode = x.UserCode,
                    UserName = x.UserName,
                    FaceTime = x.FaceTime,
                    CreateTime = DateTime.Now,
                    Active = "1",
                    SiteCode = x.Plant,
                    GateId = x.GateId,
                }).ToList();
                bool result = false;
                result = await AddFaceMachineInfoBySiteCode(faceInfo, "9A61");
                await _UserAttendanceService.UpdateListAttendanceAsync(listAttendance.Where(x => x.Plant == "9A61").ToList(), result);
                result = await AddFaceMachineInfoBySiteCode(faceInfo, "9A62");
                await _UserAttendanceService.UpdateListAttendanceAsync(listAttendance.Where(x => x.Plant == "9A62").ToList(), result);
            }
        }

        private async Task<bool> AddFaceMachineInfoBySiteCode(List<base_face_machine_info> faceInfo, string siteCode)
        {
            var connectionString = siteCode == "9A61" ? _configuration.GetConnectionString("MesCosmo9A61Connection") : _configuration.GetConnectionString("MesCosmo9A62Connection");
            var result = await _faceMachineInfoService.AddFaceMachineInfoAsync(faceInfo.Where(x => x.SiteCode == siteCode).ToList(), connectionString);
            return result;
        }
    }
}
