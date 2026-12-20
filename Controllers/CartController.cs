using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookShoppingCartMvcUI.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartRepository _cartRepo;

        public CartController(ICartRepository cartRepo)
        {
            _cartRepo = cartRepo;
        }
        public async Task<IActionResult> AddItem(int bookId, int qty = 1, int redirect = 0)
        {
            var cartCount = await _cartRepo.AddItem(bookId, qty);
            if (redirect == 0)
                return cartCount < 0 ? BadRequest() : Ok(cartCount);
            if (cartCount < 0)
                TempData["errorMessage"] = "Not enough stock for this book.";
            return RedirectToAction("GetUserCart");
        }

        public async Task<IActionResult> RemoveItem(int bookId)
        {
            var cartCount = await _cartRepo.RemoveItem(bookId);
            return RedirectToAction("GetUserCart");
        }
        public async Task<IActionResult> GetUserCart()
        {
            var cart = await _cartRepo.GetUserCart();
            return View(cart);
        }

        public  async Task<IActionResult> GetTotalItemInCart()
        {
            int cartItem = await _cartRepo.GetCartItemCount();
            return Ok(cartItem);
        }

        public  IActionResult Checkout()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(CheckoutModel model)
        {
            if (!Enum.GetNames<Constants.PaymentMethods>().Contains(model.PaymentMethod))
                ModelState.AddModelError(nameof(model.PaymentMethod), "Choose a payment method.");
            if (!ModelState.IsValid)
                return View(model);
            var (orderId, error) = await _cartRepo.DoCheckout(model);
            if (error != null)
            {
                TempData["errorMessage"] = error;
                return RedirectToAction(nameof(OrderFailure));
            }
            if (model.PaymentMethod == nameof(Constants.PaymentMethods.Online))
                return RedirectToAction("Pay", "Payment", new { orderId });
            return RedirectToAction(nameof(OrderSuccess));
        }

        public IActionResult OrderSuccess()
        {
            return View();
        }

        public IActionResult OrderFailure()
        {
            return View();
        }

    }
}
