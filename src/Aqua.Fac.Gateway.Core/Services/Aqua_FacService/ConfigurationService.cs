using Aqua.Fac.Gateway.Infrastructure.Persistence;
using Aqua.Fac.Gateway.SharedKernel.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aqua.Fac.Gateway.Core.Services
{
    public interface IConfigurationService
    {
        Task<tbl_configuration?> GetConfig(string event_type);
        Task<bool> UpdateConfig(string event_type, tbl_configuration config);
    }
    public class ConfigurationService : IConfigurationService
    {
        private readonly ApplicationDbContext _context;
        public ConfigurationService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<tbl_configuration?> GetConfig(string event_type)
        {
            var config = await _context.tbl_Configurations.FirstOrDefaultAsync(c => c.event_type == event_type);
            return config;
        }

        public async Task<bool> UpdateConfig(string event_type, tbl_configuration config)
        {
            var existingConfig = await _context.tbl_Configurations.FirstOrDefaultAsync(c => c.event_type == event_type);
            if (existingConfig == null)
            {
                return false;
            }
            existingConfig.time_last_sync = config.time_last_sync;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
