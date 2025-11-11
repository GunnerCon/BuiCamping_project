using System.Threading.Tasks;
using ProductAPI.Services;
using Microsoft.AspNetCore.Mvc;
using ProductAPI.Models;
using ProductAPI.DTOs.Account;


public class AccountController : ControllerBase
{
    private readonly AccountService _accountService;

    public AccountController(AccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _accountService.LoginAsync(request.Username, request.Password);

        if (result == null)
            return Unauthorized("Sai tài khoản hoặc mật khẩu");

        return Ok(result);
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        var success = _accountService.Register(request);
        if (!success)
        {
            return BadRequest("User da ton tai!!!!");
        }

        return Ok(new { message = "Dang ky thanh cong!" });
    }
}