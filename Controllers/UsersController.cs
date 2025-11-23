using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Models;
using BCrypt.Net;

namespace StoreManagement.Controllers
{
    [Authorize(Roles = "admin")]
    public class UsersController : Controller
    {
        private readonly AppDbContext _db;
        public UsersController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Users.OrderBy(u => u.Username).ToListAsync();
            return View(list);
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Username,Password,FullName,Role")] User vm)
        {
            if (!ModelState.IsValid) return View(vm);
            if (await _db.Users.AnyAsync(u => u.Username == vm.Username))
            {
                ModelState.AddModelError("Username", "Username đã tồn tại");
                return View(vm);
            }

            var user = new User
            {
                Username = vm.Username,
                FullName = vm.FullName,
                Role = vm.Role ?? "staff",
                CreatedAt = DateTime.UtcNow
            };
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(vm.Password ?? "123456");

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var u = await _db.Users.FindAsync(id);
            if (u == null) return NotFound();
            return View(u);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UserId,Username,FullName,Role,Password")] User vm)
        {
            if (id != vm.UserId) return BadRequest();
            var exist = await _db.Users.FindAsync(id);
            if (exist == null) return NotFound();

            exist.FullName = vm.FullName;
            exist.Role = vm.Role;
            // nếu nhập mật khẩu mới thì hash
            if (!string.IsNullOrWhiteSpace(vm.Password))
                exist.PasswordHash = BCrypt.Net.BCrypt.HashPassword(vm.Password);

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var u = await _db.Users.FindAsync(id);
            if (u == null) return NotFound();
            return View(u);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var u = await _db.Users.FindAsync(id);
            if (u != null)
            {
                _db.Users.Remove(u);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
