using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public ConfigController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        [Route("")]
        public IActionResult GetConfig() 
        {
            var config = new
            {
                AllowedHosts = _configuration["AllowedHosts"],
                Constr = _configuration["ConnectionStrings:Constr"],
                Default = _configuration["Logging:LogLevel:Default"],
                SigningKey = _configuration["SigningKey"]
            };
            return Ok(config);
        }
    }
}
