using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserIdentityApi.Data;
using UserIdentityApi.Models;

namespace UserIdentityApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthController(AppDbContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] User model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            
            model.PasswordHash = _passwordHasher.HashPassword(model, model.PasswordHash);

            _context.Users.Add(model);
            _context.SaveChanges();

            return Ok(new { message = "User registered successfully" });
        }
    }
}
