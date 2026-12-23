using AutoCare.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace AutoCare.API.Controllers;
[ApiController, Route("api/auth")]
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("register")] public Task<AuthResponse> Register(RegisterRequest r) => auth.RegisterAsync(r);
    [HttpPost("login")] public Task<AuthResponse> Login(LoginRequest r) => auth.LoginAsync(r);
}
