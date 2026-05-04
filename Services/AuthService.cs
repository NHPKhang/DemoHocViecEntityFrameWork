// AuthService.cs
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _repo;
    private readonly IConfiguration _configuration;

    public AuthService(IAuthRepository repo, IConfiguration configuration)
    {
        _repo = repo;
        _configuration = configuration;
    }

    public async Task<ServiceResult<string>> LoginAsync(string username, string password)
    {
        if (username == null || password == null)
            return ServiceResult<string>.Fail("Hãy nhập đầy đủ thông tin");
        var user = await _repo.Login(username, password);
        if (user == null)
            return ServiceResult<string>.Fail("Tài khoản hoặc mật khẩu sai!");

        // Tạo token
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            },
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return ServiceResult<string>.Ok("Đăng nhập thành công!", tokenString);
    }
}