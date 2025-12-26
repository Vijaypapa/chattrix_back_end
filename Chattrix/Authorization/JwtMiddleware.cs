using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using TLAB.Domain.Models.RequestModel;

namespace Chattrix.Authorization
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly JWTAuthManager _jWTAuthManager;

        public JwtMiddleware(RequestDelegate next, IConfiguration configuration, JWTAuthManager jWTAuthManager)
        {
            _next = next;
            _configuration = configuration;
            _jWTAuthManager = jWTAuthManager;
        }

        public async Task Invoke(HttpContext context)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (token != null)
                attachUserToContext(context, token);

            await _next(context);
        }

        private void attachUserToContext(HttpContext context, string token)
        {
            try
            {
                var Secret = _configuration.GetValue<string>("Jwt:Key");

                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(Secret);
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero // Set clockskew to zero to ensure tokens expire exactly at expiration time
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;
                var auth = new UserAuthResponseModel
                {
                    GuidId = jwtToken.Claims.FirstOrDefault(x => x.Type == "UserId")?.Value ?? string.Empty,
                    RoleId = int.TryParse(jwtToken.Claims.FirstOrDefault(x => x.Type == "RoleId")?.Value, out var roleId) ? roleId : 0,
                    RoleName = jwtToken.Claims.FirstOrDefault(x => x.Type == "RoleName")?.Value ?? string.Empty,
                    Email = jwtToken.Claims.FirstOrDefault(x => x.Type == "Email")?.Value ?? string.Empty,
                   // OrganizationId = int.TryParse(jwtToken.Claims.FirstOrDefault(x => x.Type == "OrganizationId")?.Value, out var organizationId) ? organizationId : 0,
                };

                // Use the injected _jWTAuthManager to assign the auth object
                _jWTAuthManager.auth = auth;
                context.Request.HttpContext.Items["User"] = auth; // Attach the auth data to the request context
            }
            catch (Exception ex)
            {
                // Optionally log the error here
                Console.WriteLine($"Error validating JWT token: {ex.Message}");
            }
        }
    }
}
