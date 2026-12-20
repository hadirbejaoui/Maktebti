using Maktabti.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Maktabti.Controllers;

[Authorize(Roles = nameof(Roles.Admin))]
public class AdminOperationsController : Controller
{
    private readonly IUserOrderRepository _userOrderRepository;
    public AdminOperationsController(IUserOrderRepository userOrderRepository)
    {
        _userOrderRepository = userOrderRepository;
    }

    public async Task<IActionResult> AllOrders()
    {
        var orders = await _userOrderRepository.UserOrders(true);
        return View(orders);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePaymentStatus(int orderId)
    {
        try
        {
            await _userOrderRepository.TogglePaymentStatus(orderId);
            TempData["successMessage"] = $"Payment status of order #{orderId} updated.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["errorMessage"] = ex.Message;
        }
        catch (Exception)
        {
            TempData["errorMessage"] = "The payment status could not be updated.";
        }
        return RedirectToAction(nameof(AllOrders));
    }

    public async Task<IActionResult> UpdateOrderStatus(int orderId)
    {
        var order = await _userOrderRepository.GetOrderById(orderId);
        if (order == null)
        {
            return NotFound();
        }
        var statuses = (await _userOrderRepository.GetOrderStatuses()).ToList();
        var current = statuses.First(s => s.Id == order.OrderStatusId).StatusName!;
        var orderStatusList = statuses
            .Where(s => OrderStatuses.CanChange(current, s.StatusName!))
            .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.StatusName, Selected = s.Id == order.OrderStatusId });
        var data = new UpdateOrderStatusModel
        {
            OrderId = orderId,
            OrderStatusId = order.OrderStatusId,
            OrderStatusList = orderStatusList
        };
        return View(data);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrderStatus(UpdateOrderStatusModel data)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                data.OrderStatusList = (await _userOrderRepository.GetOrderStatuses()).Select(orderStatus =>
                {
                    return new SelectListItem { Value = orderStatus.Id.ToString(), Text = orderStatus.StatusName, Selected = orderStatus.Id == data.OrderStatusId };
                });

                return View(data);
            }
            await _userOrderRepository.ChangeOrderStatus(data);
            TempData["successMessage"] = "Updated successfully";
        }
        catch (InvalidOperationException ex)
        {
            TempData["errorMessage"] = ex.Message;
        }
        catch (Exception)
        {
            TempData["errorMessage"] = "Something went wrong";
        }
        return RedirectToAction(nameof(UpdateOrderStatus), new { orderId = data.OrderId });
    }


    public async Task<IActionResult> Dashboard([FromServices] IStockRepository stockRepo, [FromServices] IBookRepository bookRepo,
        [FromServices] IUserRepository userRepo)
    {
        var orders = (await _userOrderRepository.UserOrders(true)).ToList();
        var active = orders.Where(o => o.OrderStatus.StatusName != OrderStatuses.Cancelled).ToList();
        var lowStock = (await stockRepo.GetStocks())
            .Where(s => s.Quantity <= 5)
            .OrderBy(s => s.Quantity)
            .ToList();
        var model = new DashboardModel(
            orders.Count,
            active.Where(o => o.IsPaid).Sum(o => o.OrderDetail.Sum(d => d.Quantity * d.UnitPrice)),
            active.Count(o => !o.IsPaid),
            (await bookRepo.GetBooks()).Count(),
            await userRepo.GetUsers(),
            orders.Take(5).ToList(),
            lowStock);
        return View(model);
    }

}
