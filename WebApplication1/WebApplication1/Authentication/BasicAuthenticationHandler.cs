using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace WebApplication1.Authentication
{
    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public BasicAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ISystemClock clock) : base(options, logger, encoder, clock)
        {
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            // Step 1: Check if the Authorization header exists in the request.

            if (!Request.Headers.ContainsKey("Authorization") )
             {
                // No credentials provided, authentication fails.
                // return AuthenticateResult.Fail("Missing Authorization Headers");
                return  AuthenticateResult.Fail("Missing Authorization Headers");
            }


            // Step 2: Retrieve the Authorization header value.

            var authorizationHeaderValues = Request.Headers["Authorization"].ToString();


            // Step 3: Verify that the scheme is "Basic" (case-insensitive)
            if (!authorizationHeaderValues.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            {
                return AuthenticateResult.Fail("Invalid Authorization Scheme");
            }


            // Step 4: Decode the Base64-encoded credentials.
            var encodedCredentials = authorizationHeaderValues.Substring("Basic ".Length).Trim();
            var decodedCredentialsFromBytesToString = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));


            // Step 5: Split the decoded string into username and password.
            var usernameAndPassword = decodedCredentialsFromBytesToString.Split(":");


            // Step 6: Validate the username and password.
            if (usernameAndPassword.Length != 2)
            {
                return AuthenticateResult.Fail("Invalid Authorization Header");
            }

            var username = usernameAndPassword[0];
            var password = usernameAndPassword[1];

            // Here you would typically validate the username and password against a database or other user store.
            if (username != "admin" || password != "password")
            {
                return AuthenticateResult.Fail("Invalid Username or Password");
            }

            // If we reach this point, authentication was successful.

            // I need to send the ticket: Identity(user can have many identites Like(SSN or Passport ..) + Principle:

            //claims: to store user information (key/value pairs) like (name,role,age ...)
            var identity = new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, "1"),
                new Claim(ClaimTypes.Name,username)
                
            },"Basic");

            var principle=new ClaimsPrincipal(identity);

            var ticket = new AuthenticationTicket(principle, "Basic");
            
              

            return AuthenticateResult.Success(ticket);
        }
    }
}
