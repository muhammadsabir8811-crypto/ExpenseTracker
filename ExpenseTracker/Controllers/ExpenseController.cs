using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerEF.Controllers
{
    public class ExpenseController : Controller
    {
        private readonly AppDbContext _context;

        public ExpenseController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _context.Expenses.ToListAsync();
            return View(data);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Expense expense)
        {
            if (string.IsNullOrEmpty(expense.name))
                expense.name = "No Tittle";

            if (string.IsNullOrEmpty(expense.category))
                expense.category = "General";

            if (expense.Date == default)
                expense.Date = DateTime.Now;

            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id) { 
            var expense=await _context.Expenses.FindAsync(id);
            if(expense== null)
            {
                return View("Not Found");

            }
            return View(expense);


        }

        [HttpPost]
        public async Task<IActionResult> Edit(Expense expense)
        {
            _context.Expenses.Update(expense);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);

            if (expense == null)
                return NotFound();

            _context.Expenses.Remove(expense);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


    }
}