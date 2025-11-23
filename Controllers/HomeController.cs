using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using StoreManagement.Models;

namespace StoreManagement.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context) => _context = context;

        // GET: /Home/Index
        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            // Doanh thu & số đơn hôm nay (chỉ lấy orders có OrderDate)
            var todayRevenue = await _context.Orders
                .Where(o => o.OrderDate.HasValue && o.OrderDate.Value >= today && o.OrderDate.Value < tomorrow)
                .Select(o => (decimal?)o.TotalAmount)
                .SumAsync() ?? 0m;

            var todayOrders = await _context.Orders
                .CountAsync(o => o.OrderDate.HasValue && o.OrderDate.Value >= today && o.OrderDate.Value < tomorrow);

            // Low stock (Inventory preferred)
            int lowStockCount = 0;
            if (await _context.Inventories.AnyAsync())
            {
                lowStockCount = await _context.Inventories.CountAsync(i => i.Quantity <= 5);
            }
            else
            {
                // fallback: count products with Inventory navigation (if exists)
                lowStockCount = await _context.Products
                    .Include(p => p.Inventory)
                    .CountAsync(p => p.Inventory != null && p.Inventory.Quantity <= 5);
            }

            // Active promotions: ensure StartDate/EndDate checks only when not null
            int activePromotions = 0;
            if (await _context.Promotions.AnyAsync())
            {
                activePromotions = await _context.Promotions
                    .CountAsync(p =>
                        p.Status == "active"
                        && (p.StartDate != default || p.StartDate <= today)
                        && (p.StartDate != default || p.EndDate >= today)
                    );
            }

            // Doanh thu 6 tháng gần nhất (group by year+month) - only orders with OrderDate
            var startMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-5);
            var monthlyQuery = await _context.Orders
                .Where(o => o.OrderDate.HasValue && o.OrderDate.Value >= startMonth)
                .GroupBy(o => new { Year = o.OrderDate!.Value.Year, Month = o.OrderDate!.Value.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Total = g.Sum(x => (decimal?)x.TotalAmount) ?? 0m
                })
                .ToListAsync();

            var labels = Enumerable.Range(0, 6)
                .Select(i => startMonth.AddMonths(i))
                .Select(d => d.ToString("yyyy-MM"))
                .ToArray();

            var map = monthlyQuery.ToDictionary(x => $"{x.Year}-{x.Month:D2}", x => x.Total);
            var data = labels.Select(l =>
            {
                var parts = l.Split('-');
                var key = $"{parts[0]}-{parts[1]}";
                return map.ContainsKey(key) ? map[key] : 0m;
            }).ToArray();

            // Payment method distribution (pie)
            var payments = await _context.Payments
                .Where(p => p.PaymentMethod != null)
                .GroupBy(p => p.PaymentMethod)
                .Select(g => new { Method = g.Key, Total = g.Sum(x => (decimal?)x.Amount) ?? 0m })
                .ToListAsync();

            var payLabels = payments.Select(p => p.Method ?? "Khác").ToArray();
            var payData = payments.Select(p => p.Total).ToArray();

            // Top 5 products by quantity sold (safe join)
            var topProducts = await _context.OrderItems
                .GroupBy(oi => oi.ProductId)
                .Select(g => new { ProductId = g.Key, Qty = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Qty)
                .Take(5)
                .ToListAsync();

            var topWithNames = await _context.Products
                .Where(p => topProducts.Select(t => t.ProductId).Contains(p.ProductId))
                .Select(p => new { p.ProductId, p.ProductName })
                .ToListAsync();

            var topNames = topProducts
                .Join(topWithNames, t => t.ProductId, p => p.ProductId, (t, p) => new { p.ProductName, t.Qty })
                .Select(x => x.ProductName ?? "-")
                .ToArray();

            var topQtys = topProducts
                .Join(topWithNames, t => t.ProductId, p => p.ProductId, (t, p) => t.Qty)
                .ToArray();

            // Recent orders (safe access)
            var recentOrders = await _context.Orders
                .Include(o => o.Customer)
                .OrderByDescending(o => o.OrderDate)
                .Take(8)
                .Select(o => new
                {
                    o.OrderId,
                    CustomerName = o.Customer != null ? o.Customer.Name : "Khách lẻ",
                    OrderDate = o.OrderDate, // DateTime?
                    TotalAmount = o.TotalAmount,
                    o.Status
                })
                .ToListAsync();

            ViewBag.TodayRevenue = todayRevenue;
            ViewBag.TodayOrders = todayOrders;
            ViewBag.LowStockCount = lowStockCount;
            ViewBag.ActivePromotions = activePromotions;

            ViewBag.MonthLabels = JsonSerializer.Serialize(labels);
            ViewBag.MonthData = JsonSerializer.Serialize(data);

            ViewBag.PayLabels = JsonSerializer.Serialize(payLabels);
            ViewBag.PayData = JsonSerializer.Serialize(payData);

            ViewBag.TopNames = JsonSerializer.Serialize(topNames);
            ViewBag.TopQtys = JsonSerializer.Serialize(topQtys);

            ViewBag.RecentOrders = recentOrders;

            return View();
        }

        public IActionResult Error() => View();
    }
}
