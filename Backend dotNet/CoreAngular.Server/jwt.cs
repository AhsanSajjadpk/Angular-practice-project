using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.Design;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class JwtSlidingExpirationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _config;

    public JwtSlidingExpirationMiddleware(RequestDelegate next, IConfiguration config)
    {
        _next = next;
        _config = config;
    }

    public async Task Invoke(HttpContext context)
    {
        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        if (token != null)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadToken(token) as JwtSecurityToken;

            if (jwtToken != null && jwtToken.ValidTo < DateTime.UtcNow.AddMinutes(5))
            {
                // Re-issue new token
                var username = jwtToken.Claims.First(x => x.Type == JwtRegisteredClaimNames.Sub).Value;
                var companyid = jwtToken.Claims.First(x => x.Type == "CompanyID")?.Value;
                var userid = jwtToken.Claims.First(x => x.Type == "UserID")?.Value;
                var roleID = jwtToken.Claims.First(x => x.Type == "RoleID")?.Value;
                var newToken = GenerateJwtToken(username,companyid, userid, roleID);

                // Attach refreshed token to response header
                context.Response.OnStarting(() =>
                {
                    context.Response.Headers["X-Refreshed-Token"] = newToken;
                    return Task.CompletedTask;
                });
            }
        }

        await _next(context);
    }

    private string GenerateJwtToken(string username, string companyid, string userid, string roleid)
    {
        var jwtConfig = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig["Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("CompanyID", companyid),
            new Claim("UserID", userid),
            new Claim("RoleID", roleid),
        };

        var token = new JwtSecurityToken(
            issuer: jwtConfig["Issuer"],
            audience: jwtConfig["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(int.Parse(jwtConfig["ExpireMinutes"])),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
