using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Maktabti.Repositories;

public interface IUserRepository
{
    Task<List<UserDisplayModel>> GetUsers(string sTerm = "");
    Task<UpdateUserDTO?> GetUser(string id);
    Task AddUser(AddUserDTO model);
    Task UpdateUser(UpdateUserDTO model, string currentUserId);
    Task<bool> ToggleBlock(string id, string currentUserId);
    Task DeleteUser(string id, string currentUserId);
}

public class UserRepository : IUserRepository
{
    private const string AdminRole = nameof(Roles.Admin);
    private const string UserRole = nameof(Roles.User);

    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _userManager;

    public UserRepository(ApplicationDbContext db, UserManager<IdentityUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<List<UserDisplayModel>> GetUsers(string sTerm = "")
    {
        sTerm = sTerm?.Trim().ToLower() ?? "";
        var users = await _db.Users
            .Where(u => sTerm == "" || u.UserName!.ToLower().Contains(sTerm) || u.Email!.ToLower().Contains(sTerm))
            .OrderBy(u => u.UserName)
            .ToListAsync();
        var admins = (await _userManager.GetUsersInRoleAsync(AdminRole)).Select(u => u.Id).ToHashSet();
        var orders = await _db.Orders
            .GroupBy(o => o.UserId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        return users.Select(u => new UserDisplayModel(u.Id, u.UserName!, u.Email ?? "", admins.Contains(u.Id),
            IsBlocked(u), orders.GetValueOrDefault(u.Id))).ToList();
    }

    public async Task<UpdateUserDTO?> GetUser(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
            return null;
        return new UpdateUserDTO
        {
            Id = user.Id,
            Email = user.Email,
            UserName = user.UserName,
            IsAdmin = await _userManager.IsInRoleAsync(user, AdminRole)
        };
    }

    public async Task AddUser(AddUserDTO model)
    {
        using var transaction = await _db.Database.BeginTransactionAsync();
        var user = new IdentityUser { UserName = model.Email, Email = model.Email, EmailConfirmed = true };
        Check(await _userManager.CreateAsync(user, model.Password!));
        Check(await _userManager.AddToRoleAsync(user, model.IsAdmin ? AdminRole : UserRole));
        await transaction.CommitAsync();
    }

    public async Task UpdateUser(UpdateUserDTO model, string currentUserId)
    {
        using var transaction = await _db.Database.BeginTransactionAsync();
        var user = await Find(model.Id);
        var wasAdmin = await _userManager.IsInRoleAsync(user, AdminRole);

        // an admin cannot remove their own rights, so one admin always remains
        if (user.Id == currentUserId && wasAdmin && !model.IsAdmin)
            throw new InvalidOperationException("You cannot remove your own administrator role.");

        Check(await _userManager.SetUserNameAsync(user, model.UserName));
        if (wasAdmin != model.IsAdmin)
        {
            var oldRole = wasAdmin ? AdminRole : UserRole;
            if (await _userManager.IsInRoleAsync(user, oldRole))
                Check(await _userManager.RemoveFromRoleAsync(user, oldRole));
            Check(await _userManager.AddToRoleAsync(user, model.IsAdmin ? AdminRole : UserRole));
        }
        if (!string.IsNullOrEmpty(model.NewPassword))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            Check(await _userManager.ResetPasswordAsync(user, token, model.NewPassword));
        }
        Check(await _userManager.UpdateSecurityStampAsync(user)); // refreshes the user's session
        await transaction.CommitAsync();
    }

    public async Task<bool> ToggleBlock(string id, string currentUserId)
    {
        if (id == currentUserId)
            throw new InvalidOperationException("You cannot block your own account.");
        var user = await Find(id);
        var block = !IsBlocked(user);
        Check(await _userManager.SetLockoutEnabledAsync(user, true));
        Check(await _userManager.SetLockoutEndDateAsync(user, block ? DateTimeOffset.MaxValue : null));
        Check(await _userManager.UpdateSecurityStampAsync(user));
        return block;
    }

    public async Task DeleteUser(string id, string currentUserId)
    {
        if (id == currentUserId)
            throw new InvalidOperationException("You cannot delete your own account.");
        var user = await Find(id);
        if (await _db.Orders.AnyAsync(o => o.UserId == id))
            throw new InvalidOperationException("This user has orders and cannot be deleted. Block the account instead.");

        using var transaction = await _db.Database.BeginTransactionAsync();
        _db.ShoppingCarts.RemoveRange(_db.ShoppingCarts.Where(c => c.UserId == id));
        await _db.SaveChangesAsync();
        Check(await _userManager.DeleteAsync(user));
        await transaction.CommitAsync();
    }

    private static bool IsBlocked(IdentityUser user) => user.LockoutEnd > DateTimeOffset.UtcNow;

    private async Task<IdentityUser> Find(string id) =>
        await _userManager.FindByIdAsync(id) ?? throw new InvalidOperationException("User not found.");

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
    }
}
