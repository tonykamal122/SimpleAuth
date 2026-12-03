
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SmartResortProject.Data;
using SmartResortProject.DTOs;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Microsoft.IdentityModel.Tokens;

namespace SmartResortProject.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IConfiguration configuration
) : ControllerBase
{
    // REGISTER
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserDto request)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);

        if (existingUser != null)
        {
            return BadRequest(new
            {
                Message = "Email already exists"
            });
        }

        var user = new ApplicationUser
        {
            FullName = request.FullName,
            UserName = request.Email,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber
        };

        var result = await userManager.CreateAsync(
            user,
            request.Password
        );

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                Errors = result.Errors.Select(e => e.Description)
            });
        }

        return Ok(new
        {
            Message = "Your account has been created"
        });
    }

    // LOGIN
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginUserDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);

        if (user == null)
            return Unauthorized("Invalid Email or Password");

        var result = await signInManager.CheckPasswordSignInAsync(
            user,
            dto.Password,
            lockoutOnFailure: false
        );

        if (!result.Succeeded)
            return Unauthorized("Invalid Email or Password");

        var accessToken = GenerateAccessToken(user);

        return Ok(new
        {
            AccessToken = accessToken,
            TokenType = "Bearer",
            ExpiresInMinutes = 30,

            User = new
            {
                user.Id,
                user.FullName,
                user.Email,
                user.PhoneNumber
            }
        });
    }

    // GENERATE JWT token
    private string GenerateAccessToken(ApplicationUser user)
    {
        //payload tokens
        var claims = new List<Claim>
        {
            new Claim(
                JwtRegisteredClaimNames.Sub,
                user.Id
            ),

            new Claim(
                JwtRegisteredClaimNames.Email,
                user.Email!
            ),

            new Claim(
                JwtRegisteredClaimNames.Name,
                user.FullName
            ),

            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()
            )
        };
        //get jwt secret key from appsettings
        var jwtSettings = configuration.GetSection("Jwt");

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings["Key"]!)
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var expires = DateTime.UtcNow.AddMinutes(
            double.Parse(jwtSettings["DurationInMinutes"]!)
        );

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    
}
