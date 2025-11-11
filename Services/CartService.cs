using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProductAPI.Models;
using ProductAPI.Data;

namespace ProductAPI.Services
{
    public class CartService
    {
        private readonly ApplicationDbContext _context;

        public CartService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Cart?> GetCartAsync(int accountId)
        {
            return await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.AccountId == accountId);
        }

        public async Task AddToCartAsync(int accountId, int productId, int quantity)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.AccountId == accountId);

            if(cart == null)
            {
                cart = new Cart { AccountId = accountId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if(item != null)
            {
                item.Quantity += quantity;
            }
            else
            {
                cart.Items.Add(new CartItem {  
                    ProductId = productId,
                    Quantity = quantity
                });
            }
            await _context.SaveChangesAsync();
        }
    }
}