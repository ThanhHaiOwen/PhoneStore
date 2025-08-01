using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PhoneStore.Models;

namespace PhoneStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoleController(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var roles = _roleManager.Roles.ToList();
            return View(roles);
        }

        // GET: Role/Users
        public async Task<IActionResult> Users()
        {
            var users = _userManager.Users.ToList();
            var userRoles = new List<UserRoleViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userRoles.Add(new UserRoleViewModel
                {
                    User = user,
                    Roles = roles.ToList()
                });
            }

            return View(userRoles);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole(string roleName)
        {
            if (!string.IsNullOrEmpty(roleName))
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    var result = await _roleManager.CreateAsync(new IdentityRole(roleName));
                    if (result.Succeeded)
                    {
                        TempData["SuccessMessage"] = $"Role '{roleName}' đã được tạo thành công!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = $"Lỗi khi tạo role: {string.Join(", ", result.Errors.Select(e => e.Description))}";
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = $"Role '{roleName}' đã tồn tại!";
                }
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteRole(string roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role != null)
            {
                var result = await _roleManager.DeleteAsync(role);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Role '{role.Name}' đã được xóa thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Lỗi khi xóa role: {string.Join(", ", result.Errors.Select(e => e.Description))}";
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Role/AssignAdminRole
        [HttpPost]
        public async Task<IActionResult> AssignAdminRole(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                // Kiểm tra xem role Admin có tồn tại không
                if (!await _roleManager.RoleExistsAsync("Admin"))
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                // Gán role Admin cho user
                var result = await _userManager.AddToRoleAsync(user, "Admin");
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Đã cấp quyền Admin cho user '{user.UserName}' thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Lỗi khi cấp quyền Admin: {string.Join(", ", result.Errors.Select(e => e.Description))}";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Không tìm thấy user!";
            }
            return RedirectToAction(nameof(Users));
        }

        // POST: Role/RemoveAdminRole
        [HttpPost]
        public async Task<IActionResult> RemoveAdminRole(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                // Xóa role Admin khỏi user
                var result = await _userManager.RemoveFromRoleAsync(user, "Admin");
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Đã thu hồi quyền Admin của user '{user.UserName}' thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Lỗi khi thu hồi quyền Admin: {string.Join(", ", result.Errors.Select(e => e.Description))}";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Không tìm thấy user!";
            }
            return RedirectToAction(nameof(Users));
        }

        // POST: Role/AssignWarehouseStaffRole
        [HttpPost]
        public async Task<IActionResult> AssignWarehouseStaffRole(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                // Kiểm tra xem role WarehouseStaff có tồn tại không
                if (!await _roleManager.RoleExistsAsync("WarehouseStaff"))
                {
                    await _roleManager.CreateAsync(new IdentityRole("WarehouseStaff"));
                }

                // Gán role WarehouseStaff cho user
                var result = await _userManager.AddToRoleAsync(user, "WarehouseStaff");
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Đã cấp quyền Nhân viên kho cho user '{user.UserName}' thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Lỗi khi cấp quyền Nhân viên kho: {string.Join(", ", result.Errors.Select(e => e.Description))}";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Không tìm thấy user!";
            }
            return RedirectToAction(nameof(Users));
        }

        // POST: Role/RemoveWarehouseStaffRole
        [HttpPost]
        public async Task<IActionResult> RemoveWarehouseStaffRole(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                // Xóa role WarehouseStaff khỏi user
                var result = await _userManager.RemoveFromRoleAsync(user, "WarehouseStaff");
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Đã thu hồi quyền Nhân viên kho của user '{user.UserName}' thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Lỗi khi thu hồi quyền Nhân viên kho: {string.Join(", ", result.Errors.Select(e => e.Description))}";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Không tìm thấy user!";
            }
            return RedirectToAction(nameof(Users));
        }

        // POST: Role/DeleteUser
        [HttpPost]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                // Kiểm tra xem user có phải là admin hiện tại không
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser != null && currentUser.Id == user.Id)
                {
                    TempData["ErrorMessage"] = "Không thể xóa tài khoản của chính mình!";
                    return RedirectToAction(nameof(Users));
                }

                // Kiểm tra xem user có phải là admin duy nhất không
                var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
                if (adminUsers.Count == 1 && adminUsers.First().Id == user.Id)
                {
                    TempData["ErrorMessage"] = "Không thể xóa admin duy nhất trong hệ thống!";
                    return RedirectToAction(nameof(Users));
                }

                // Xóa user
                var result = await _userManager.DeleteAsync(user);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Đã xóa tài khoản user '{user.UserName}' thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Lỗi khi xóa user: {string.Join(", ", result.Errors.Select(e => e.Description))}";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Không tìm thấy user!";
            }
            return RedirectToAction(nameof(Users));
        }

        // Action để kiểm tra và tạo role User nếu chưa có
        [HttpPost]
        public async Task<IActionResult> EnsureUserRole()
        {
            if (!await _roleManager.RoleExistsAsync("User"))
            {
                var result = await _roleManager.CreateAsync(new IdentityRole("User"));
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "Role 'User' đã được tạo thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Lỗi khi tạo role User: {string.Join(", ", result.Errors.Select(e => e.Description))}";
                }
            }
            else
            {
                TempData["InfoMessage"] = "Role 'User' đã tồn tại trong hệ thống.";
            }
            return RedirectToAction(nameof(Index));
        }
    }

    // ViewModel cho User và Roles
    public class UserRoleViewModel
    {
        public ApplicationUser User { get; set; } = null!;
        public List<string> Roles { get; set; } = new List<string>();
    }
} 