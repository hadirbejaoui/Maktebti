using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookShoppingCartMvcUI.Controllers;

[Authorize]
public class PaymentController : Controller
{
    private readonly IPaymentRepository _paymentRepo;

    public PaymentController(IPaymentRepository paymentRepo)
    {
        _paymentRepo = paymentRepo;
    }

    public async Task<IActionResult> Pay(int orderId)
    {
        try
        {
            return View(await _paymentRepo.GetPayment(orderId));
        }
        catch (InvalidOperationException ex)
        {
            TempData["errorMessage"] = ex.Message;
            return RedirectToAction("UserOrders", "UserOrder");
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Pay(PaymentModel model)
    {
        try
        {
            // the amount shown always comes from the database, not from the form
            model.Amount = (await _paymentRepo.GetPayment(model.OrderId)).Amount;
        }
        catch (InvalidOperationException ex)
        {
            TempData["errorMessage"] = ex.Message;
            return RedirectToAction("UserOrders", "UserOrder");
        }

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _paymentRepo.Pay(model);
        }
        catch (InvalidOperationException ex)
        {
            TempData["errorMessage"] = ex.Message;
            return View(model);
        }

        TempData["successMessage"] = $"Payment accepted for order #{model.OrderId}.";
        return RedirectToAction("UserOrders", "UserOrder");
    }
}
