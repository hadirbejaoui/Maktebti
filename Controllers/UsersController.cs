using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Maktabti.Controllers;

[Authorize(Roles = nameof(Roles.Admin))]
public class UsersController : Controller
{
    private readonly IUserRepository _userRepo;

    public UsersController(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(string sTerm = "")
    {
        ViewData["sTerm"] = sTerm;
        ViewData["currentUserId"] = CurrentUserId;
        return View(await _userRepo.GetUsers(sTerm));
    }

    public IActionResult AddUser() => View(new AddUserDTO());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddUser(AddUserDTO model)
    {
        if (!ModelState.IsValid)
            return View(model);
        try
        {
            await _userRepo.AddUser(model);
        }
        catch (InvalidOperationException ex)
        {
            TempData["errorMessage"] = ex.Message;
            return View(model);
        }
        TempData["successMessage"] = "User added successfully";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> UpdateUser(string id)
    {
        var user = await _userRepo.GetUser(id);
        return user is null ? NotFound() : View(user);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateUser(UpdateUserDTO model)
    {
        if (!ModelState.IsValid)
            return View(model);
        try
        {
            await _userRepo.UpdateUser(model, CurrentUserId);
        }
        catch (InvalidOperationException ex)
        {
            TempData["errorMessage"] = ex.Message;
            return View(model);
        }
        TempData["successMessage"] = "User updated successfully";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleBlock(string id)
    {
        try
        {
            var blocked = await _userRepo.ToggleBlock(id, CurrentUserId);
            TempData["successMessage"] = blocked ? "User blocked" : "User unblocked";
        }
        catch (InvalidOperationException ex)
        {
            TempData["errorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(string id)
    {
        try
        {
            await _userRepo.DeleteUser(id, CurrentUserId);
            TempData["successMessage"] = "User deleted successfully";
        }
        catch (InvalidOperationException ex)
        {
            TempData["errorMessage"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
