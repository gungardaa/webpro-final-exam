using FinalExam.Data;
using FinalExam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalExam.Controllers
{
    public class StatistikController : Controller
    {
        private readonly AppDbContext _context;

        public StatistikController(AppDbContext context)
        {
            _context = context;
        }

        private int? GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        public IActionResult Index()
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var totalTasks = _context.Tugas
                .Include(t => t.MataKuliah)
                .Where(t => t.MataKuliah.UserId == userId)
                .ToList();

            var totalCount = totalTasks.Count;
            var doneCount = totalTasks.Count(t => t.Status == "selesai");
            var pendingCount = totalTasks.Count(t => t.Status != "selesai");

            var stats = _context.StatistikTugas.FirstOrDefault(s => s.UserId == userId);
            if (stats == null)
            {
                stats = new StatistikTugas
                {
                    UserId = userId.Value,
                    TotalTugas = totalCount,
                    TugasSelesai = doneCount,
                    TugasBelum = pendingCount,
                    UpdatedAt = DateTime.Now
                };
                _context.StatistikTugas.Add(stats);
            }
            else
            {
                stats.TotalTugas = totalCount;
                stats.TugasSelesai = doneCount;
                stats.TugasBelum = pendingCount;
                stats.UpdatedAt = DateTime.Now;
            }
            _context.SaveChanges();

            return View(stats);
        }
    }
}
