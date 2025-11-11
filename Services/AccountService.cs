using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProductAPI.Data;
using ProductAPI.DTOs.Account;
using ProductAPI.Models;

namespace ProductAPI.Services;

public class AccountService
{
    private readonly ApplicationDbContext _context;

    public AccountService(ApplicationDbContext context)
    {  
        _context = context;
    }

    // Login 
    public async Task<LoginResponse> LoginAsync(string username, string password)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.Username == username && a.Password == password);

        if (account == null)
            return null;

        return new LoginResponse
        {
            Username = account.Username,
            // thêm các thông tin khác nếu cần
        };
    }

    // Register
    public bool Register(RegisterRequest request)
    {
        var existing = _context.Accounts.FirstOrDefault(a => a.Username == request.Username);
        if(existing != null)
        {
            return false;
        }

        var account = new Account
        {
            Username = request.Username,
            Password = request.Password,
            Role = request.Role
        };

        _context.Accounts.Add(account);
        _context.SaveChanges();
        return true;
    }
}