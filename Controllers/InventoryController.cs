using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Models;

namespace StoreManagement.Controllers
{
    [Authorize]
    public class InventoryController : Controller
    {
        private readonly AppDbContext _db;

        public InventoryController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string search,String sortBy, int page = 1, int pageSize = 10)
        {
            var query = _db.Inventories.Include(i => i.Product).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(i => i.Product!.ProductName.Contains(search));

            // Tổng số bản ghi
            var totalCount = await query.CountAsync();

            // Lấy dữ liệu của trang hiện tại
            var items = await query
                .OrderBy(i => i.InventoryId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Gửi thông tin phân trang sang View
            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.Search = search;

            query = sortBy switch
            {
                "quantity_asc" => query.OrderBy(i => i.Quantity),
                "quantity_desc" => query.OrderByDescending(i => i.Quantity),
                "name_asc" => query.OrderBy(i => i.Product!.ProductName),
                "name_desc" => query.OrderByDescending(i => i.Product!.ProductName),
                _ => query.OrderBy(i => i.InventoryId)
            };

             totalCount = await query.CountAsync();

             items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.PageSize = pageSize;
            ViewBag.Search = search;
            ViewBag.SortBy = sortBy;

            return View(items);

        }
        // Hiển thị form cập nhật
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var inventory = _db.Inventories
                .Include(i => i.Product)
                .FirstOrDefault(i => i.InventoryId == id);

            if (inventory == null)
                return NotFound();

            return View(inventory);
        }

        // --- GET: hiển thị form cập nhật ---
        [HttpGet]
        public IActionResult Edits(int id)
        {
            var inventory = _db.Inventories
                .Include(i => i.Product)
                .FirstOrDefault(i => i.InventoryId == id);

            if (inventory == null)
                return NotFound();

            return View(inventory);
        }

        // --- POST: nhận dữ liệu cập nhật ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int inventoryId, int quantity)
        {
            var inventory = _db.Inventories
                .FirstOrDefault(i => i.InventoryId == inventoryId);

            if (inventory == null)
                return NotFound();

            inventory.Quantity = quantity;
            _db.SaveChanges();

            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Details(int id)
        {
            var item = await _db.Inventories.Include(i => i.Product)
                .FirstOrDefaultAsync(i => i.InventoryId == id);
            if (item == null) return NotFound();
            return View(item);
        }

      
        
           

    }
}
