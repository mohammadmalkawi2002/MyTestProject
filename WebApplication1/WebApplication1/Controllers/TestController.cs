using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {

        private static List<string> Names=new List<string>() 
        { 
        "Ali","Lana","Sara","Lama"
        };
        [HttpGet]
        public IActionResult GetTest() 
        { 
        
            return Ok(Names);
        }
    }
}
