using LeaveManagementSystem.Data;
using LeaveManagementSystem.Models;
using LeaveManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace LeaveManagementSystem.Controllers
{
    public class LeaveRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public LeaveRequestsController(ApplicationDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public IActionResult Index()
        {
            return View(_context.LeaveRequests.ToList());
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(LeaveRequest request)
        {
            request.Status = "Pending";
            _context.LeaveRequests.Add(request);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Approve(int id)
        {
            var request = _context.LeaveRequests.Find(id);
            request.Status = "Approved";
            _context.SaveChanges();

            _emailService.SendEmail("employee@company.com",
                "Leave Request Approved",
                $"Your leave from {request.StartDate.ToShortDateString()} to {request.EndDate.ToShortDateString()} has been approved.");

            return RedirectToAction("Index");
        }

        public IActionResult Reject(int id)
        {
            var request = _context.LeaveRequests.Find(id);
            request.Status = "Rejected";
            _context.SaveChanges();

            _emailService.SendEmail("employee@company.com",
                "Leave Request Rejected",
                $"Your leave request has been rejected.");

            return RedirectToAction("Index");
        }
    }
}
