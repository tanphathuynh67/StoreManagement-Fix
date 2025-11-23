using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Models;

namespace StoreManagement.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly AppDbContext _db;
        public ProductsController(AppDbContext db) => _db = db;

        // INDEX: server-side pagination, default pageSize = 10
        // Query params: q, categoryId, supplierId, minPrice, maxPrice, sortBy, page, pageSize
        public async Task<IActionResult> Index(
            string q,
            int? categoryId,
            int? supplierId,
            decimal? minPrice,
            decimal? maxPrice,
            string sortBy,
            int page = 1,
            int pageSize = 10) // default 10 rows per page
        {
            // base query including navigation properties used in view
            var query = _db.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Inventory)
                .AsQueryable();

            // filters
            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(p =>
                    EF.Functions.Like(p.ProductName, $"%{q}%") ||
                    (p.Barcode != null && EF.Functions.Like(p.Barcode, $"%{q}%"))
                );
                ViewBag.Query = q;
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
                ViewBag.CategoryId = categoryId;
            }

            if (supplierId.HasValue)
            {
                query = query.Where(p => p.SupplierId == supplierId.Value);
                ViewBag.SupplierId = supplierId;
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
                ViewBag.MinPrice = minPrice;
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
                ViewBag.MaxPrice = maxPrice;
            }

            // sorting
            query = sortBy switch
            {
                "name_desc" => query.OrderByDescending(p => p.ProductName),
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                _ => query.OrderBy(p => p.ProductName) // default name_asc
            };
            ViewBag.SortBy = sortBy;

            // ensure sane pageSize and compute paging
            pageSize = pageSize <= 0 ? 10 : pageSize;
            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            if (totalPages == 0) totalPages = 1;
            page = Math.Max(1, Math.Min(page, totalPages));

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // ViewBag values used by Index.cshtml to render pagination and preserve filters
            ViewBag.Categories = new SelectList(await _db.Categories.ToListAsync(), "CategoryId", "CategoryName");
            ViewBag.Suppliers = new SelectList(await _db.Suppliers.ToListAsync(), "SupplierId", "Name");
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = totalCount;

            return View(items);
        }

        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var product = await _db.Products
                .Include(p => p.Inventory)
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return NotFound();
            return View(product);
        }

        // CREATE GET
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = new SelectList(await _db.Categories.ToListAsync(), "CategoryId", "CategoryName");
            ViewBag.Suppliers = new SelectList(await _db.Suppliers.ToListAsync(), "SupplierId", "Name");
            return View();
        }

        // CREATE POST
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductName,Barcode,Price,Unit,CategoryId,SupplierId")] Product model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(await _db.Categories.ToListAsync(), "CategoryId", "CategoryName");
                ViewBag.Suppliers = new SelectList(await _db.Suppliers.ToListAsync(), "SupplierId", "Name");
                return View(model);
            }

            model.CreatedAt = DateTime.UtcNow;
            _db.Products.Add(model);
            await _db.SaveChangesAsync();

            // create inventory record if schema expects it
            try
            {
                var inv = new Inventory { ProductId = model.ProductId, Quantity = 0, UpdatedAt = DateTime.UtcNow };
                _db.Inventories.Add(inv);
                await _db.SaveChangesAsync();
            }
            catch
            {
                // if Inventory table or FK not present, ignore gracefully
            }

            return RedirectToAction(nameof(Index));
        }

        // EDIT GET
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            ViewBag.Categories = new SelectList(await _db.Categories.ToListAsync(), "CategoryId", "CategoryName", product.CategoryId);
            ViewBag.Suppliers = new SelectList(await _db.Suppliers.ToListAsync(), "SupplierId", "Name", product.SupplierId);
            return View(product);
        }

        // EDIT POST
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductId,ProductName,Barcode,Price,Unit,CategoryId,SupplierId")] Product model)
        {
            if (id != model.ProductId) return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(await _db.Categories.ToListAsync(), "CategoryId", "CategoryName", model.CategoryId);
                ViewBag.Suppliers = new SelectList(await _db.Suppliers.ToListAsync(), "SupplierId", "Name", model.SupplierId);
                return View(model);
            }

            var exist = await _db.Products.FindAsync(id);
            if (exist == null) return NotFound();

            // update allowed fields
            exist.ProductName = model.ProductName;
            exist.Barcode = model.Barcode;
            exist.Price = model.Price;
            exist.Unit = model.Unit;
            exist.CategoryId = model.CategoryId;
            exist.SupplierId = model.SupplierId;

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // DELETE GET
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product != null)
            {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
