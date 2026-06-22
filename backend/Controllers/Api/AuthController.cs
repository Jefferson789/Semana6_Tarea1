using Microsoft.AspNetCore.Antiforgery; 
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Semana4_Tarea1.DTOs;
using System.Security.Claims;

namespace Semana4_Tarea1.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAntiforgery _antiforgery; 

        public AuthController(
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager,
            IAntiforgery antiforgery) 
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _antiforgery = antiforgery; 
        }

        [HttpPost("login")]
        [AllowAnonymous]
       
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new LoginResponse
                {
                    Success = false,
                    Message = "Datos de formulario inválidos"
                });
            }

            var result = await _signInManager.PasswordSignInAsync(
                request.Email,
                request.Password,
                isPersistent: true,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(request.Email);
                await _signInManager.RefreshSignInAsync(user!);

                return Ok(new LoginResponse
                {
                    Success = true,
                    Message = "Inicio de sesión exitoso",
                    UserName = user!.UserName,
                    Email = user.Email,
                    SessionId = HttpContext.Session.Id
                });
            }

            if (result.IsLockedOut)
            {
                return StatusCode(423, new LoginResponse
                {
                    Success = false,
                    Message = "Cuenta bloqueada por demasiados intentos fallidos."
                });
            }

            return Unauthorized(new LoginResponse
            {
                Success = false,
                Message = "Email o contraseña incorrectos"
            });
        }

        [HttpPost("logout")]
        [Authorize]
        
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return Ok(new { message = "Sesión cerrada exitosamente" });
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult GetCurrentUser()
        {
            var user = HttpContext.User;

            if (user?.Identity?.IsAuthenticated != true)
            {
                return Unauthorized(new UserInfoResponse { IsAuthenticated = false });
            }

            return Ok(new UserInfoResponse
            {
                IsAuthenticated = true,
                UserName = user.Identity.Name,
                Email = user.FindFirst(ClaimTypes.Email)?.Value
            });
        }
       
        [HttpGet("csrf-token")]
        [AllowAnonymous]
        public IActionResult GetCsrfToken()
        {
            var tokens = _antiforgery.GetAndStoreTokens(HttpContext); 
            return Ok(new { token = tokens.RequestToken });
        }
    }
}