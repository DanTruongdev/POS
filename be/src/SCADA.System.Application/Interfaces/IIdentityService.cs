using Microsoft.AspNetCore.Identity;

namespace SCADA.System.Application.Interfaces;

public interface IIdentityService
{
    Task<IdentityUser<Guid>?> GetUserByIdAsync(Guid userId);
    Task<IdentityUser<Guid>?> GetUserByEmailAsync(string email);
    Task<(Common.Models.Result<Guid> Result, IdentityUser<Guid>? User)> CreateUserAsync(string userName, string email, string password);
    Task<bool> CheckPasswordAsync(IdentityUser<Guid> user, string password);
    Task<SignInResult> PasswordSignInAsync(IdentityUser<Guid> user, string password, bool lockoutOnFailure, bool isPersistent);
    Task<Common.Models.Result> ChangePasswordAsync(IdentityUser<Guid> user, string currentPassword, string newPassword);
    Task<IList<string>> GetRolesAsync(IdentityUser<Guid> user);
    Task<IdentityResult> AddToRoleAsync(IdentityUser<Guid> user, string role);
    Task<bool> IsInRoleAsync(IdentityUser<Guid> user, string role);
    Task<IdentityResult> CreateRoleAsync(string role);
}
