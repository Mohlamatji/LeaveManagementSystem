using LeaveManagementSystem.Data;
using LeaveManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace LeaveManagementSystem.Controllers
{
    public class LeaveBalancesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LeaveBalancesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.LeaveBalances.ToList());
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(LeaveBalance balance)
        {
            if (ModelState.IsValid)
            {
                _context.LeaveBalances.Add(balance);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(balance);
        }

        public IActionResult Edit(int id)
        {
            var balance = _context.LeaveBalances.Find(id);
            return View(balance);
        }

        [HttpPost]
        public IActionResult Edit(LeaveBalance balance)
        {
            if (ModelState.IsValid)
            {
                _context.LeaveBalances.Update(balance);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(balance);
        }

        public IActionResult Delete(int id)
        {
            var balance = _context.LeaveBalances.Find(id);
            _context.LeaveBalances.Remove(balance);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
