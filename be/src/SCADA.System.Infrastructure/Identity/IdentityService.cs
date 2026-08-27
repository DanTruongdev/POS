using Microsoft.AspNetCore.Identity;
using SCADA.System.Application.Common.Models;
using SCADA.System.Application.Interfaces;
using SCADA.System.Infrastructure.Persistence;

namespace SCADA.System.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public IdentityService(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        RoleManager<IdentityRole<Guid>> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    public async Task<IdentityUser<Guid>?> GetUserByIdAsync(Guid userId)
    {
        return await _userManager.FindByIdAsync(userId.ToString());
    }

    public async Task<IdentityUser<Guid>?> GetUserByEmailAsync(string email)
    {
        return await _userManager.FindByEmailAsync(email);
    }

    public async Task<(Result<Guid> Result, IdentityUser<Guid>? User)> CreateUserAsync(string userName, string email, string password)
    {
        var user = new User
        {
            UserName = userName,
            Email = email,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return (Result<Guid>.Failure(errors), null);
        }

        return (Result<Guid>.Success(user.Id), user);
    }

    public async Task<bool> CheckPasswordAsync(IdentityUser<Guid> user, string password)
    {
        return await _userManager.CheckPasswordAsync((User)user, password);
    }

    public async Task<SignInResult> PasswordSignInAsync(IdentityUser<Guid> user, string password, bool lockoutOnFailure, bool isPersistent)
    {
        return await _signInManager.PasswordSignInAsync((User)user, password, lockoutOnFailure, isPersistent);
    }

    public async Task<Result> ChangePasswordAsync(IdentityUser<Guid> user, string currentPassword, string newPassword)
    {
        var result = await _userManager.ChangePasswordAsync((User)user, currentPassword, newPassword);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return Result.Failure(errors);
        }

        return Result.Success();
    }

    public async Task<IList<string>> GetRolesAsync(IdentityUser<Guid> user)
    {
        return await _userManager.GetRolesAsync((User)user);
    }

    public async Task<IdentityResult> AddToRoleAsync(IdentityUser<Guid> user, string role)
    {
        return await _userManager.AddToRoleAsync((User)user, role);
    }

    public async Task<bool> IsInRoleAsync(IdentityUser<Guid> user, string role)
    {
        return await _userManager.IsInRoleAsync((User)user, role);
    }

    public async Task<IdentityResult> CreateRoleAsync(string role)
    {
        if (!await _roleManager.RoleExistsAsync(role))
        {
            return await _roleManager.CreateAsync(new IdentityRole<Guid>(role));
        }

        return IdentityResult.Success;
    }
}
