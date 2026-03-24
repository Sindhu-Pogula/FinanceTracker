using FinanceTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
public class FinanceController : Controller
{
    private readonly AppDbContext _context;
    public FinanceController(AppDbContext context)
    {
        _context = context;
    }
    public IActionResult Index(string search)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return RedirectToAction("Login", "Account");
        var transactions = _context.Transactions
            .Where(x => x.UserId == userId)
            .Include(t => t.Category)
            .OrderByDescending(x => x.Date)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.ToLower();
            transactions = transactions.Where(t =>
                t.Title.ToLower().Contains(search) ||
                t.Category!.Name.ToLower().Contains(search));
        }
        var list = transactions.ToList();
        DateTime today = DateTime.Today;
        ViewBag.TotalIncome = list
            .Where(x => x.Category!.Name == "Salary")
            .Sum(x => x.Amount);
        ViewBag.TotalExpense = list
            .Where(x => x.Category!.Name != "Salary" && x.Date <= today)
            .Sum(x => x.Amount);
        ViewBag.UpcomingBills = list
            .Where(x => x.Category!.Name != "Salary" && x.Date > today)
            .Sum(x => x.Amount);
        ViewBag.Balance = ViewBag.TotalIncome - ViewBag.TotalExpense;
        ViewBag.Categories = _context.Categories
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }).ToList();
        ViewData["search"] = search;
        return View(list);
    }
    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Categories = _context.Categories
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }).ToList();
        return View();
    }
    [HttpPost]
    public IActionResult Create(Transaction transaction)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return RedirectToAction("Login", "Account");
        if (transaction.CategoryId == -1 || transaction.CategoryId == 0)
        {
            ModelState.Remove("CategoryId");
        }
        if ((transaction.CategoryId == -1 || transaction.CategoryId == 0)
            && !string.IsNullOrWhiteSpace(transaction.NewCategory))
        {
            var name = transaction.NewCategory.Trim().ToLower();
            var category = _context.Categories
                .FirstOrDefault(c => c.Name.ToLower() == name);
            if (category == null)
            {
                category = new Category { Name = transaction.NewCategory.Trim() };
                _context.Categories.Add(category);
                _context.SaveChanges();
            }
            transaction.CategoryId = category.Id;
        }
        if (ModelState.IsValid)
        {
            transaction.UserId = userId.Value;
            _context.Transactions.Add(transaction);
            _context.SaveChanges();
            TempData["Success"] = "Transaction added successfully";
            return RedirectToAction("Index");
        }
        ViewBag.Categories = _context.Categories
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }).ToList();
        return View(transaction);
    }
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var transaction = _context.Transactions
            .Include(t => t.Category) 
            .FirstOrDefault(t => t.Id == id);
        return View(transaction);
    }
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var transaction = _context.Transactions.Find(id);
        if (transaction != null)
        {
            _context.Transactions.Remove(transaction);
            _context.SaveChanges();
            TempData["Success"] = "Transaction deleted successfully";
        }
        return RedirectToAction("Index");
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Transaction transaction)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return RedirectToAction("Login", "Account");
        var existing = _context.Transactions
            .FirstOrDefault(t => t.Id == transaction.Id && t.UserId == userId);
        if (existing == null)
            return NotFound();
        if (existing.Date <= DateTime.Today)
        {
            existing.Date = transaction.Date;
            TempData["Success"] = "Date updated successfully (locked record)";
        }
        else
        {
            existing.Title = transaction.Title;
            existing.Amount = transaction.Amount;
            existing.CategoryId = transaction.CategoryId;
            existing.Date = transaction.Date;
            TempData["Success"] = "Updated successfully";
        }
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
    [HttpPost]
    public JsonResult AddCategory(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Json(new { success = false });
        var category = new Category { Name = name };
        _context.Categories.Add(category);
        _context.SaveChanges();
        return Json(new { success = true, id = category.Id, name = category.Name });
    }
}
