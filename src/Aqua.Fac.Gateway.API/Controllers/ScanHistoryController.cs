using Aqua.Fac.Gateway.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace Aqua.Fac.Gateway.API.Controllers
{
    public class ScanHistoryController : BaseApiController
    {
        private readonly IScanHistoryService _scanHistoryService;
        public ScanHistoryController(IScanHistoryService scanHistoryService)
        {
            _scanHistoryService = scanHistoryService;
        }

        [HttpGet(Name = "GetScanActual24HoursByDate")]
        public async Task<IActionResult> GetScanActual24HoursByDateAsync(string Work_Cell_Code, DateTime date)
        {
            var result = await _scanHistoryService.GetHourlyCountsAsync(Work_Cell_Code, date);
            return Ok(data: result);
        }
    }
}
