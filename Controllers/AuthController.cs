using Microsoft.AspNetCore.Mvc;
using ShoppingCartApi.Data;
using ShoppingCartApi.DTOs;
using ShoppingCartApi.Models;
using ShoppingCartApi.Services;
using Microsoft.EntityFrameworkCore;

namespace ShoppingCartApi.Controllers
{


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
private readonly ApplicationDbContext _context;
private readonly JwtService _jwtService;

public AuthController(ApplicationDbContext context, JwtService jwtService)
{
_context = context;
_jwtService = jwtService;
}



[HttpPost("register")]
public async Task<IActionResult> Register(RegisterDto dto)
{
var existingUser = await _context.Users
.FirstOrDefaultAsync(x => x.Email == dto.Email);

if (existingUser != null)
{
return BadRequest("Email already exists");
}

var user = new User
{
Name = dto.Name,
Email = dto.Email,
Password = dto.Password,
Role = dto.Role
};

_context.Users.Add(user);
await _context.SaveChangesAsync();

return Ok("User Registered Successfully");
}



[HttpPost("login")]
public async Task<IActionResult> Login(LoginDto dto)
        {
            var  existingUser= await _context.Users
            .FirstOrDefaultAsync(x=>x.Email==dto.Email && x.Password==dto.Password);

            if (existingUser == null)
            {
                return BadRequest("user doesnot Exist");
            }
            
            var token=_jwtService.GenerateToken(existingUser);

            return Ok(new
            {
                token=token
            }
            );

            

        }

}
}
