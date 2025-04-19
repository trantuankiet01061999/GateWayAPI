using Aqua.Fac.Gateway.Infrastructure.Persistence;
using Aqua.Fac.Gateway.SharedKernel.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqua.Fac.Gateway.Core.Services
{
    public interface IUserAttendanceService
    {
        Task<bool> AddAttendanceAsync(List<tbl_user_attendance> tbl_User_Attendances);
        Task<List<UserAttendance>> GetListAttendanceAsync(DateTime lastSyncTime);
        Task<bool> UpdateListAttendanceAsync(List<UserAttendance> userAttendances, bool status);
    }
    public class UserAttendanceService : IUserAttendanceService
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;
        public UserAttendanceService(
            ApplicationDbContext context,
            IConfiguration configuration
        ) 
        { 
            _context = context;
            _configuration = configuration;
        }
        public async Task<bool> AddAttendanceAsync(List<tbl_user_attendance> tbl_User_Attendances)
        {
            if (tbl_User_Attendances == null || !tbl_User_Attendances.Any())
            {
                return false;
            }
            try
            {
                await _context.tbl_User_Attendances.AddRangeAsync(tbl_User_Attendances);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        [Obsolete]
        public async Task<List<UserAttendance>> GetListAttendanceAsync_Closed(DateTime lastSyncTime)
        {
            var connectionStringEPAD = _configuration.GetConnectionString("DefaultConnection");
            List<UserAttendance> userAttendances = new();

            using (var connection = new SqlConnection(connectionStringEPAD))
            {
                await connection.OpenAsync();

                string query = "SELECT ua.user_attendance_id, ua.user_code, ua.face_time, ua.gate_id, ua.remark, ua.status, " +
                               "ui.user_name, ui.plant, ui.position, ui.department_code, ui.department_name, ui.is_active, ui.departure_time, ui.entry_time, ui.created_date " +
                               "FROM tbl_User_Attendances ua " +
                               "LEFT JOIN tbl_User_Infos ui ON ua.user_code = ui.user_code " +
                               "WHERE face_time > @CheckTime";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CheckTime", lastSyncTime);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            UserAttendance userAttendance = new()
                            {
                                UserAttendanceId = reader.GetString(reader.GetOrdinal("user_attendance_id")),
                                UserCode = reader.GetString(reader.GetOrdinal("user_code")),
                                FaceTime = reader.GetDateTime(reader.GetOrdinal("face_time")),
                                GateId = reader.GetString(reader.GetOrdinal("gate_id")),
                                Remark = reader.GetString(reader.GetOrdinal("remark")),
                                Status = reader.GetString(reader.GetOrdinal("status")),
                                UserName = reader.GetString(reader.GetOrdinal("user_name")),
                                Plant = reader.GetString(reader.GetOrdinal("plant")),
                                Position = reader.GetString(reader.GetOrdinal("position")),
                                DepartmentCode = reader.GetString(reader.GetOrdinal("department_code")),
                                DepartmentName = reader.GetString(reader.GetOrdinal("department_name")),
                                UserIsActive = reader.GetString(reader.GetOrdinal("is_active")),
                                DepartureTime = reader.IsDBNull(reader.GetOrdinal("departure_time")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("departure_time")),
                                EntryTime = reader.IsDBNull(reader.GetOrdinal("entry_time")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("entry_time")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("created_date"))
                            };
                            userAttendances.Add(userAttendance);
                        }
                    }
                }
            }
            return userAttendances;
        }

        public async Task<List<UserAttendance>> GetListAttendanceAsync(DateTime lastSyncTime)
        {
            //string[] departmentNames = { "REF PRODUCTION", "WM PRODUCTION" };
            var userAttendances = await (from ua in _context.tbl_User_Attendances
                                         join ui in _context.tbl_User_Infos on ua.user_code equals ui.user_code into uai
                                         from ui in uai.DefaultIfEmpty()
                                         where (ua.face_time > lastSyncTime || ua.status == false) && (ui.department_name == "REF PRODUCTION" || ui.department_name == "WM PRODUCTION")
                                         select new UserAttendance
                                         {
                                             UserAttendanceId = ua.user_attendance_id,
                                             UserCode = ua.user_code,
                                             FaceTime = ua.face_time,
                                             GateId = ua.gate_id,
                                             Remark = ua.remark,
                                             Status = ua.status.ToString(),
                                             UserName = ui.user_name,
                                             Plant = ui.plant,
                                             Position = ui.position,
                                             DepartmentCode = ui.department_code,
                                             DepartmentName = ui.department_name,
                                             UserIsActive = ui.is_active,
                                             DepartureTime = ui.departure_time,
                                             EntryTime = ui.entry_time,
                                             CreatedDate = ui.created_date
                                         }).ToListAsync();
            return userAttendances;
        }

        public async Task<bool> UpdateListAttendanceAsync(List<UserAttendance> userAttendances, bool status)
        {
            if (userAttendances == null || !userAttendances.Any())
            {
                return false;
            }
            try
            {
                var attendanceIds = userAttendances.Select(a => a.UserAttendanceId).ToList();
                var existingAttendances = await _context.tbl_User_Attendances
                                                        .Where(a => attendanceIds.Contains(a.user_attendance_id))
                                                        .ToListAsync();

                foreach (var existingAttendance in existingAttendances)
                {
                    if (status)
                    {
                        existingAttendance.status = true;
                        existingAttendance.remark ??= $"Sync time: {DateTime.Now:yyyyMMddHHmmss}|";                            
                        existingAttendance.remark += "Sync Success";
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(existingAttendance.remark))
                        {
                            var splitRemark = existingAttendance.remark.Split("|");
                            string? retrytext = splitRemark?.FirstOrDefault(x => x.Contains("Retry"))?.Trim();
                            int retryCount = 0;
                            if (retrytext != null)
                                retryCount = int.Parse(retrytext.Split('-').Last().Trim());
                            retryCount++;
                            if (retryCount >= 5)
                            {
                                existingAttendance.status = true;
                                //existingAttendance.remark = "Cancel Sync";
                                existingAttendance.remark += "|Cancel Sync";
                            }
                            else
                            {
                                existingAttendance.remark = splitRemark?.First() + $";{DateTime.Now:yyyyMMddHHmmss}|";
                                existingAttendance.remark += $"Retry - {retryCount}";
                            } 
                        }
                        else
                        {
                            existingAttendance.remark = $"Sync time: {DateTime.Now:yyyyMMddHHmmss}|";
                            existingAttendance.remark += "Retry - 1";
                        }
                    }
                }
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
