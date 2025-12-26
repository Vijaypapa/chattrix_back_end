using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TLAB.Domain.Models.RequestModel;

public class JWTAuthManager
{
    private readonly IConfiguration _config;
    public UserAuthResponseModel auth { get; set; }

    public JWTAuthManager(IConfiguration config)
    {
        _config = config;
    }

    public string GenerateAccessToken(UserAuthResponseModel user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.GuidId),
            new Claim("UserId", user.GuidId),
            new Claim("Email", user.Email),
            new Claim("RoleId", user.RoleId.ToString()),
            new Claim("RoleName", user.RoleName)
        };

        return GenerateJWT(claims, TimeSpan.FromMinutes(30)); // Short-lived token
    }

    public string GenerateRefreshTokenForAWeek(UserAuthResponseModel user)
    {
        var claims = new List<Claim>
        {
            new Claim("UserId", user.GuidId),
            new Claim("TokenType", "Refresh")
        };

        return GenerateJWT(claims, TimeSpan.FromDays(7)); // Long-lived token
    }

    public string GenerateRefreshTokenForAHour(UserAuthResponseModel user)
    {
        var claims = new List<Claim>
        {
            new Claim("UserId", user.GuidId),
            new Claim("TokenType", "Refresh")
        };

        return GenerateJWT(claims, TimeSpan.FromHours(1));
    }

    private string GenerateJWT(List<Claim> claims, TimeSpan duration)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            _config["Jwt:Issuer"],
            _config["Jwt:Audience"],
            claims,
            expires: DateTime.UtcNow.Add(duration),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
    {
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"])),
            ValidateLifetime = false // allow expired token
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        try
        {
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                return null;
            }
            return principal;
        }
        catch
        {
            return null;
        }
    }

    #region DevNotes:
    //1. Access Token
    //A JWT(JSON Web Token) used to authenticate API requests.
    //Contains user details like ID, roles, expiration time, etc.
    //Has a short expiration time(e.g., 15-30 minutes) for security.
    //Once expired, the user cannot access protected resources.

    //2. Refresh Token
    //A long-lived token stored securely(e.g., in the database).
    //Used to get a new Access Token without asking the user to log in again.
    //Typically valid for days or weeks(e.g., 7 days or 30 days).
    //Not sent with every request like the access token.

    // Step Description
    //1	User logs in with email & password.
    //2	Server validates credentials and creates an Access Token & Refresh Token.
    //3	Access Token is sent to the user and used for API requests.
    //4	If the Access Token expires, the client sends the Refresh Token to get a new Access Token.
    //5	Server validates the Refresh Token, generates a new Access Token, and sends it back.
    //6	If the Refresh Token is invalid or expired, the user must log in again.


    //    Step Action
    //1️⃣	User logs in with email, password, and "Remember Me" option.
    //2️⃣	Server generates Access Token(short/long) & Refresh Token(7-30 days).
    //3️⃣	Tokens are stored in localStorage(short-term) or HTTP-only cookies(long-term).
    //4️⃣	API requests use the Access Token for authentication.
    //5️⃣	When Access Token expires, the Refresh Token is used to get a new Access Token.
    //6️⃣	If Refresh Token is expired, user must log in again.
    #endregion
}
