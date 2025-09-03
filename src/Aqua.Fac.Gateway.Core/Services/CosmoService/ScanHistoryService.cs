using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
namespace Aqua.Fac.Gateway.Core.Services
{
    public interface IScanHistoryService
    {
        Task<Dictionary<int, int>> GetHourlyCountsAsync(string Work_Cell_Code, DateTime date);
    }
    public class ScanHistoryService : IScanHistoryService
    {
        private readonly IConfiguration _configuration;
        public ScanHistoryService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<Dictionary<int, int>> GetHourlyCountsAsync(string Work_Cell_Code, DateTime date)
        {
            try
            {
                var connectionString = _configuration.GetConnectionString("MesCosmo9A62Connection");
                var hourlyCounts = Enumerable.Range(0, 24).ToDictionary(hour => hour, hour => 0);

                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string query = @"
                        SELECT HOUR(ScanTime) +1 AS Hour, COUNT(*) AS Count
                        FROM bns_pm_scanhistory_month
                        WHERE Work_Cell_Code = @Work_Cell_Code AND DATE(ScanTime) = @Date
                        GROUP BY HOUR(ScanTime) +1";

                    //string query = @"
                    //    SELECT HOUR(DATE_ADD(ScanTime, INTERVAL -1 HOUR)) AS Hour, COUNT(*) AS Count
                    //    FROM bns_pm_scanhistory_month
                    //    WHERE Work_Cell_Code = @Work_Cell_Code AND DATE(DATE_ADD(ScanTime, INTERVAL -1 HOUR)) = @Date
                    //    GROUP BY HOUR(DATE_ADD(ScanTime, INTERVAL -1 HOUR));";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Work_Cell_Code", Work_Cell_Code);
                        command.Parameters.AddWithValue("@Date", date.Date);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                int hour = reader.GetInt32(reader.GetOrdinal("Hour"));
                                int count = reader.GetInt32(reader.GetOrdinal("Count")); 
                                hourlyCounts[hour] = count;
                            }
                        }
                    }
                    await connection.CloseAsync();
                }
                return hourlyCounts;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
