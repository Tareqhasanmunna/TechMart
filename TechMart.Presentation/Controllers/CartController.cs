using Microsoft.AspNetCore.Mvc;
using TechMart.BusinessLogic.Services;
using TechMart.BusinessLogic.Interfaces;

namespace TechMart.Presentation.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }
        private string GetCartSessionId()
        {
            if (!HttpContext.Session.TryGetValue("CartSessionId", out var value))
            {
                var newSessionId = Guid.NewGuid().ToString();
                HttpContext.Session.SetString("CartSessionId", newSessionId);
                return newSessionId;
            }
            return HttpContext.Session.GetString("CartSessionId")!;
        }

        public async Task<IActionResult> Index()
        {
            var cartSessionId = GetCartSessionId();
            var cartItems = await _cartService.GetCartItemsAsync(cartSessionId);
            var subtotal = await _cartService.GetCartTotalAsync(cartSessionId);

            ViewBag.Subtotal = subtotal;

            return View(cartItems);
        }
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity)
        {
            var cartSessionId = GetCartSessionId();
            await _cartService.AddToCartAsync(cartSessionId, productId, quantity);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            var cartSessionId = GetCartSessionId();
            await _cartService.UpdateQuantityAsync(cartSessionId, productId, quantity);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            var cartSessionId = GetCartSessionId();
            await _cartService.RemoveFromCartAsync(cartSessionId, productId);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> ClearCart()
        {
            var cartSessionId = GetCartSessionId();
            await _cartService.ClearCartAsync(cartSessionId);
            return RedirectToAction("Index");
        }
    }
}
