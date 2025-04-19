using Aqua.Fac.Gateway.SharedKernel.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Data.SqlClient;

namespace Aqua.Fac.Gateway.Core.Services
{
    public interface ITA_TimeLogService
    {
        Task<List<TA_TimeLog>> GetTimeLogsByTime(DateTime time);
    }

    public class TA_TimeLogService : ITA_TimeLogService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<DataSynchronizationService> _logger;

        public TA_TimeLogService(IConfiguration configuration, ILogger<DataSynchronizationService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        [Obsolete]
        public async Task<List<TA_TimeLog>> GetTimeLogsByTime(DateTime time)
        {
            var connectionStringEPAD = _configuration.GetConnectionString("EPADLogConnection");
            List<TA_TimeLog> timeLogs = [];

            using (var connection = new SqlConnection(connectionStringEPAD))
            {
                await connection.OpenAsync();

                string query = "SELECT EmployeeATID, EmployeeCode, Time, CompanyIndex, WorkCode, MachineSerial, InOutMode, SpecifiedMode, Action, UpdatedDate, UpdatedUser , EventIndex, Suggest " +
                               "FROM TA_TimeLog WHERE Time > @CheckTime";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CheckTime", time);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            TA_TimeLog log = new()
                            {
                                EmployeeATID = reader.GetString(reader.GetOrdinal("EmployeeATID")),
                                EmployeeCode = reader.IsDBNull(reader.GetOrdinal("EmployeeCode")) ? "" : reader.GetString(reader.GetOrdinal("EmployeeCode")),
                                Time = reader.GetDateTime(reader.GetOrdinal("Time")),
                                CompanyIndex = reader.GetInt32(reader.GetOrdinal("CompanyIndex")),
                                WorkCode = reader.IsDBNull(reader.GetOrdinal("WorkCode")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("WorkCode")),
                                MachineSerial = reader.GetString(reader.GetOrdinal("MachineSerial")),
                                InOutMode = reader.GetInt16(reader.GetOrdinal("InOutMode")),
                                SpecifiedMode = reader.GetInt16(reader.GetOrdinal("SpecifiedMode")),
                                Action = reader.IsDBNull(reader.GetOrdinal("Action")) ? null : reader.GetString(reader.GetOrdinal("Action")),
                                UpdatedDate = reader.IsDBNull(reader.GetOrdinal("UpdatedDate")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("UpdatedDate")),
                                UpdatedUser = reader.IsDBNull(reader.GetOrdinal("UpdatedUser")) ? null : reader.GetString(reader.GetOrdinal("UpdatedUser")),
                                EventIndex = reader.IsDBNull(reader.GetOrdinal("EventIndex")) ? (long?)null : reader.GetInt64(reader.GetOrdinal("EventIndex")),
                                Suggest = reader.IsDBNull(reader.GetOrdinal("Suggest")) ? (bool?)null : reader.GetBoolean(reader.GetOrdinal("Suggest")),
                            };
                            timeLogs.Add(log);
                        }
                    }
                }
                await connection.CloseAsync();
            }

            return timeLogs;
        }
    }
}
