using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingCartApi.Data;
using ShoppingCartApi.DTOs;
using ShoppingCartApi.Models;
using System.Security.Claims;


namespace ShoppingCartApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext _context;


        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize(Roles ="User")]
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart(AddCartDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));


            var product = await _context.Products
                .FirstOrDefaultAsync(x => x.Id == dto.ProductId);


            if (product == null)
            {
                return NotFound("Product not found");
            }


            var cartItem = new CartItem
            {
                UserId = userId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            };
            _context.CartItems.Add(cartItem);
            await _context.SaveChangesAsync();


            return Ok("Product Added To Cart");
        }


        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));


            var cart = await _context.CartItems
                .Include(x => x.Product)
                .Where(x => x.UserId == userId)
                .Select(x => new
                {
                    x.Id,
                    ProductName = x.Product.Name,
                    x.Quantity,
                    x.Product.Price,
                    Total = x.Quantity * x.Product.Price
                })
                .ToListAsync();


            return Ok(cart);
        }
    }
}
