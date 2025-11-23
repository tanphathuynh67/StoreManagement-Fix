using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Models;

namespace StoreManagement.Controllers
{
	[Authorize]
	public class PromotionsController : Controller
	{
		private readonly AppDbContext _db;
		public PromotionsController(AppDbContext db) => _db = db;


		// INDEX: server-side pagination, default pageSize = 10
		// Query params: q, promotionId, startDate, endDate, page, pageSize
		public async Task<IActionResult> Index(
			string inputSearch,
			DateTime? startDate,
			DateTime? endDate,
			int page = 1,
			int pageSize = 5)
		{
			var query = _db.Promotions.AsQueryable();

			// filters
			if (!string.IsNullOrWhiteSpace(inputSearch))
			{
				query = query.Where(p => EF.Functions.Like(p.PromoCode, $"%{inputSearch}%"));
				ViewBag.InputSearch = inputSearch;
			}
			else
			{
				ViewBag.InputSearch = "";
			}

			if (startDate.HasValue)
			{
				query = query.Where(p => p.StartDate >= startDate);
				ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
			}
			else
			{
				ViewBag.StartDate = "";
			}

			if (endDate.HasValue)
			{
				query = query.Where(p => p.EndDate <= endDate);
				ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");
			}
			else
			{
				ViewBag.EndDate = "";
			}

			int totalCount = await query.CountAsync();

			int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);


			var promotions = await query
				.OrderByDescending(p => p.StartDate)
				.Take(pageSize)
				.ToListAsync();

			ViewBag.PageSize = pageSize;
			ViewBag.CurrentPage = page;
			ViewBag.TotalPages = totalPages;
			ViewBag.TotalCount = totalCount;

			return View(promotions);
		}

		public IActionResult Create()
		{
			return View(new Promotion
			{
				StartDate = DateTime.Today,
				EndDate = DateTime.Today.AddDays(7),
				DiscountType = "percent",
				Status = "active",
				MinOrderAmount = 0,
				UsageLimit = 0,
			});
		}

		[HttpPost, ValidateAntiForgeryToken]
		public async Task<IActionResult> Create([Bind("PromoCode,Description,DiscountType,DiscountValue,MinOrderAmount,StartDate,EndDate,Status,UsageLimit")] Promotion model)
		{
			if (await _db.Promotions.AnyAsync(p => p.PromoCode == model.PromoCode))
			{
				ModelState.AddModelError("PromoCode", "Mã khuyến mãi đã tồn tại.");
			}
			if (!ModelState.IsValid)
			{
				return View(model);
			}
			_db.Promotions.Add(model);
			await _db.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Edit(int id)
		{
			var p = await _db.Promotions.FindAsync(id);
			if (p == null) return NotFound();
			return View(p);
		}

		[HttpPost, ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, Promotion model)
		{
			if (id != model.PromoId) return BadRequest();
			if (!ModelState.IsValid)
			{
				return View(model);
			}
			var exist = await _db.Promotions.FindAsync(id);
			if (exist == null) return NotFound();

			exist.PromoCode = model.PromoCode;
			exist.Description = model.Description;
			exist.DiscountType = model.DiscountType;
			exist.DiscountValue = model.DiscountValue;
			exist.MinOrderAmount = model.MinOrderAmount;
			exist.StartDate = model.StartDate;
			exist.EndDate = model.EndDate;
			exist.Status = model.Status;
			exist.UsageLimit = model.UsageLimit;

			await _db.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Details(int id)
		{
			var p = await _db.Promotions.FindAsync(id);
			if (p == null) return NotFound();
			return View(p);
		}

		public async Task<IActionResult> Delete(int id)
		{
			var p = await _db.Promotions.FindAsync(id);
			if (p == null) return NotFound();
			return View(p);
		}

		[HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var p = await _db.Promotions.FindAsync(id);
			if (p != null)
			{
				_db.Promotions.Remove(p);
				await _db.SaveChangesAsync();
			}
			return RedirectToAction(nameof(Index));
		}
	}
}
