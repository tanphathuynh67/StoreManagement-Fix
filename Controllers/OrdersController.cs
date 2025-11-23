using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Models;

namespace StoreManagement.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly AppDbContext _db;
        public OrdersController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Orders
                .Include(o => o.Customer)
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await _db.Orders
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .Include(o => o.Customer)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return NotFound();
            return View(order);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Customers = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                await _db.Customers.ToListAsync(), "CustomerId", "Name");
            ViewBag.Products = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                await _db.Products.ToListAsync(), "ProductId", "ProductName");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int? customerId)
        {
            var form = Request.Form;
            var productIds = form["productId"].ToArray();
            var qtys = form["quantity"].ToArray();

            if (productIds.Length == 0 || qtys.Length == 0)
            {
                ModelState.AddModelError("", "Bạn phải thêm ít nhất 1 sản phẩm.");
                ViewBag.Customers = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _db.Customers.ToListAsync(), "CustomerId", "Name");
                ViewBag.Products = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _db.Products.ToListAsync(), "ProductId", "ProductName");
                return View();
            }

            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                var order = new Order
                {
                    CustomerId = customerId,
                    UserId = int.TryParse(User.FindFirst("UserId")?.Value, out var uid) ? uid : (int?)null,
                    OrderDate = DateTime.UtcNow,
                    Status = "pending",
                    TotalAmount = 0m,
                    DiscountAmount = 0m
                };
                _db.Orders.Add(order);
                await _db.SaveChangesAsync();

                decimal total = 0m;
                for (int i = 0; i < productIds.Length; i++)
                {
                    if (!int.TryParse(productIds[i], out var pid)) continue;
                    if (!int.TryParse(qtys[i], out var q) || q <= 0) continue;

                    var product = await _db.Products.FindAsync(pid);
                    if (product == null) continue;

                    var price = product.Price;
                    var subtotal = price * q;

                    _db.OrderItems.Add(new OrderItem
                    {
                        OrderId = order.OrderId,
                        ProductId = pid,
                        Quantity = q,
                        Price = price,
                        Subtotal = subtotal
                    });

                    // Update inventory
                    var inv = await _db.Inventories.FirstOrDefaultAsync(x => x.ProductId == pid);
                    if (inv != null)
                    {
                        inv.Quantity = Math.Max(0, inv.Quantity - q);
                        inv.UpdatedAt = DateTime.UtcNow;
                    }

                    total += subtotal;
                }

                order.TotalAmount = total;
                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                return RedirectToAction(nameof(Details), new { id = order.OrderId });
            }
            catch
            {
                await tx.RollbackAsync();
                ModelState.AddModelError("", "Tạo đơn thất bại.");
                ViewBag.Customers = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _db.Customers.ToListAsync(), "CustomerId", "Name");
                ViewBag.Products = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _db.Products.ToListAsync(), "ProductId", "ProductName");
                return View();
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order != null)
            {
                foreach (var it in order.Items)
                {
                    var inv = await _db.Inventories.FirstOrDefaultAsync(x => x.ProductId == it.ProductId);
                    if (inv != null)
                        inv.Quantity += it.Quantity;
                }

                _db.OrderItems.RemoveRange(order.Items);
                _db.Orders.Remove(order);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
