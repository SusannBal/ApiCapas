using Api_Capas.Data;
using Api_Capas.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace Api_Capas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly BdContext _db;

        public UserController(BdContext db) => _db = db;

       
        [HttpGet]
        [Authorize(Roles = "Admin")]  
        public async Task<IActionResult> GetAll()
        {
            var users = await _db.Users
                .Select(u => new
                {
                    u.Id,
                    u.Email,
                    u.Role
                })
                .ToListAsync();

            return Ok(users);
        }

        
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var user = await _db.Users
                .Where(u => u.Id == id)
                .Select(u => new
                {
                    u.Id,
                    u.Email,
                    u.Role
                })
                .FirstOrDefaultAsync();

            if (user is null)
                return NotFound("Usuario no encontrado");

            return Ok(user);
        }

        
        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (userId is null)
                return Unauthorized();

            var user = await _db.Users
                .Where(u => u.Id == Guid.Parse(userId))
                .Select(u => new
                {
                    u.Id,
                    u.Email,
                    u.Role
                })
                .FirstOrDefaultAsync();

            return Ok(user);
        }

        
        [HttpPost("register")]
        [AllowAnonymous]  
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var existe = await _db.Users.AnyAsync(u => u.Email == request.Email);
            if (existe)
                return Conflict("El email ya está registrado");

            var user = new Models.User
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = "User"
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = user.Id }, new
            {
                user.Id,
                user.Email,
                user.Role
            });
        }

        
        [HttpPut("{id}/role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateRole(Guid id, [FromBody] UpdateRoleRequest request)
        {
            var user = await _db.Users.FindAsync(id);

            if (user is null)
                return NotFound("Usuario no encontrado");

            user.Role = request.RoleName;
            await _db.SaveChangesAsync();

            return Ok(new { user.Id, user.Email, user.Role });
        }

       
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = await _db.Users.FindAsync(id);

            if (user is null)
                return NotFound("Usuario no encontrado");

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
