using Microsoft.AspNetCore.Mvc;
using TechMart.BusinessLogic.Services;
using TechMart.BusinessLogic.Interfaces;
using TechMart.DataAccess.Interfaces;

namespace TechMart.Presentation.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ICheckoutService _checkoutService;
        private readonly IOrderRepo _orderRepo;
        public CheckoutController(ICheckoutService checkoutService, IOrderRepo orderRepo)
        {
            _checkoutService = checkoutService;
            _orderRepo = orderRepo;
        }
        private string GetCartSessionId()
        {
            return HttpContext.Session.GetString("CartSessionId") ?? string.Empty;
        }
        public async Task<IActionResult> Index()
        {
            var sessionId = GetCartSessionId();

            if (string.IsNullOrEmpty(sessionId))
            {
                return RedirectToAction("Index", "Cart"); 
            }

            try
            {
                var summary = await _checkoutService.GetCheckoutSummaryAsync(sessionId);

                if (summary.Subtotal == 0)
                {
                    return RedirectToAction("Index", "Cart");
                }

                return View(summary);
            }
            catch (Exception)
            {
                return RedirectToAction("Index", "Cart");
            }
        }
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(string shippingAddress)
        {
            var sessionId = GetCartSessionId();

            if (string.IsNullOrWhiteSpace(shippingAddress))
            {
                ModelState.AddModelError("", "Shipping address is required.");
                var summary = await _checkoutService.GetCheckoutSummaryAsync(sessionId);
                return View("Index", summary);
            }

            try
            {
                var order = await _checkoutService.PlaceOrderAsync(sessionId, shippingAddress);
                return RedirectToAction("Confirmation", new { id = order.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                var summary = await _checkoutService.GetCheckoutSummaryAsync(sessionId);
                return View("Index", summary);
            }
        }


        public async Task<IActionResult> Confirmation(int id)
        {
            var order = await _orderRepo.GetOrderByIdAsync(id);

            if (order == null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(order);
        }
    }
}
