using Aqua.Fac.Gateway.SharedKernel.Entities.cosmo;
using MySql.Data.MySqlClient;

namespace Aqua.Fac.Gateway.Core.Services
{
    public interface IFaceMachineInfoService
    {
        Task<bool> AddFaceMachineInfoAsync(List<base_face_machine_info> base_Face_Machine_Infos, string? connectionString);
    }
    public class FaceMachineInfoService : IFaceMachineInfoService
    {
        public async Task<bool> AddFaceMachineInfoAsync(List<base_face_machine_info> base_Face_Machine_Infos, string? connectionString)
        {
            if (connectionString == null) return false;

            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (var info in base_Face_Machine_Infos)
                        {
                            var command = new MySqlCommand("INSERT INTO base_face_machine_info (user_code, user_name, face_time, up_adress, create_time, active, site_code, gate_id) VALUES (@UserCode, @UserName, @FaceTime, @UpAddress, @CreateTime, @Active, @SiteCode, @GateId)", connection, transaction);
                            command.Parameters.AddWithValue("@UserCode", info.UserCode ?? (object)DBNull.Value);
                            command.Parameters.AddWithValue("@UserName", info.UserName ?? (object)DBNull.Value);
                            command.Parameters.AddWithValue("@FaceTime", info.FaceTime ?? (object)DBNull.Value);
                            command.Parameters.AddWithValue("@UpAddress", info.UpAddress ?? (object)DBNull.Value);
                            command.Parameters.AddWithValue("@CreateTime", info.CreateTime ?? (object)DBNull.Value);
                            command.Parameters.AddWithValue("@Active", info.Active ?? (object)DBNull.Value);
                            command.Parameters.AddWithValue("@SiteCode", info.SiteCode ?? (object)DBNull.Value);
                            command.Parameters.AddWithValue("@GateId", info.GateId ?? (object)DBNull.Value);
                            await command.ExecuteNonQueryAsync();
                        }

                        transaction.Commit();
                        await connection.CloseAsync();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        await connection.CloseAsync();
                        return false;
                    }
                }
            }
        }
    }
}
