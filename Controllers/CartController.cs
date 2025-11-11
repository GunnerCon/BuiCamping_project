using System.Diagnostics.Eventing.Reader;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using ProductAPI.Data;
using ProductAPI.Models;
using ProductAPI.Services;

[ApiController]
[Route("api/[Controller]")]
public class CartController : ControllerBase
{
    private readonly CartService _cartService;

    public CartController(CartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet("{accountId}")]
    public async Task<IActionResult> GetCart(int accountId)
    {
        var cart = await _cartService.GetCartAsync(accountId);
        if(cart == null)
        {
            return NotFound();
        }
        return Ok(cart);
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddToCart(int accountId, int productId, int quantity)
    {
        await _cartService.AddToCartAsync(accountId, productId, quantity);
        return Ok("Da them gio hang!!");
    }


}