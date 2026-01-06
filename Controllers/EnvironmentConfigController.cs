using Core8WebApiProj.Models;
using Microsoft.AspNetCore.Mvc;

namespace Core8WebApiProj.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EnvironmentConfigController : ControllerBase
    {
        private readonly ILogger<EnvironmentConfigController> _logger;

        public EnvironmentConfigController(ILogger<EnvironmentConfigController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetEnvironmentVariables")]
        public List<ConfigValues> Get()
        {
            ConfigValues configValues = new ConfigValues
            {
                From_EmailAddress = Environment.GetEnvironmentVariable("FROM_EMAILADDRESS"),
                TO_EmailAddress = Environment.GetEnvironmentVariable("TO_EMAILADDRESS")
            };
            return new List<ConfigValues> { configValues };
        }
    }
}
