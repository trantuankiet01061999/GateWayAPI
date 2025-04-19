using Aqua.Fac.Gateway.SharedKernel.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using System.Net;

namespace Aqua.Fac.Gateway.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BaseApiController : Controller
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;

        public BaseApiController(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _configuration = configuration;

            ChangeToken.OnChange(
                () => _configuration.GetSection("JobSchedules").GetReloadToken(),
                async () => await _serviceProvider.UpdateJobSchedules());
        }

        public BaseApiController()
        {
        }
        protected virtual IActionResult Ok(HttpStatusCode status = HttpStatusCode.OK, string title = "Succeeded", string? url = null, Dictionary<string, string>? detail = null, object? data = null)
        {
            var resultMst = new ResultMsg<object>
            {
                Status = status,
                Title = title,
                Url = url,
                Detail = detail,
                Data = data
            };
            return Ok(resultMst);
        }
    }
}
