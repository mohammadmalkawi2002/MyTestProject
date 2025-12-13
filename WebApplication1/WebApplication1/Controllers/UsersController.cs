using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApplication1.Data;
using WebApplication1.Dto;
using WebApplication1.Entity;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(JwtOptions jwtOptions,AppDbContext dbContext) : ControllerBase
    {

       
        [HttpPost]
        [Route("auth")]
        public ActionResult<string> AuthenticateUser (AuthenticationRequest request) 
        {

            var user = dbContext.Set<User>()
          .FirstOrDefault(user => user.UserName == request.Username && user.Password ==request.Password);


            if (user is null)
                return Unauthorized("oops!! Invalid Credentials");

            
            var tokenHandler = new JwtSecurityTokenHandler();

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = jwtOptions.Issuer,
                Audience = jwtOptions.Audience,
                SigningCredentials = new SigningCredentials
         (new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)), SecurityAlgorithms.HmacSha256),

                 Expires= DateTime.UtcNow.AddMinutes(jwtOptions.Lifetime),
                Subject = new ClaimsIdentity(new Claim[] 
                {
                new (ClaimTypes.NameIdentifier,user.Id.ToString()),
                new(ClaimTypes.Name,user.UserName) ,
                new(ClaimTypes.Role,"Admin"),
                
                })



            };

            var securityToken = tokenHandler.CreateToken(tokenDescriptor);

           var accessToken= tokenHandler.WriteToken(securityToken); //convert secutityToken obj To Combact String
        

            return Ok(accessToken);
        }
    }
}
