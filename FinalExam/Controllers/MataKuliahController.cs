using FinalExam.Data;
using FinalExam.Models;
using Microsoft.AspNetCore.Mvc;

namespace FinalExam.Controllers
{
    public class MataKuliahController : Controller
    {
        private readonly AppDbContext _context;

        public MataKuliahController(AppDbContext context)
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

            var data = _context.MataKuliah
                .Where(m => m.UserId == userId)
                .ToList();

            return View(data);
        }

        public IActionResult Create()
        {
            if (GetUserId() == null)
                return RedirectToAction("Login", "Auth");

            return View();
        }

        [HttpPost]
        public IActionResult Create(MataKuliah mataKuliah)
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Auth");

            mataKuliah.UserId = userId.Value;
            mataKuliah.CreatedAt = DateTime.Now;
            mataKuliah.UpdatedAt = DateTime.Now;

            _context.MataKuliah.Add(mataKuliah);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var data = _context.MataKuliah
                .FirstOrDefault(m => m.Id == id && m.UserId == userId);

            if (data == null)
                return NotFound();

            return View(data);
        }

        [HttpPost]
        public IActionResult Edit(MataKuliah mataKuliah)
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var data = _context.MataKuliah
                .FirstOrDefault(m => m.Id == mataKuliah.Id && m.UserId == userId);

            if (data == null)
                return NotFound();

            data.KodeMatkul = mataKuliah.KodeMatkul;
            data.NamaMatkul = mataKuliah.NamaMatkul;
            data.UpdatedAt = DateTime.Now;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var data = _context.MataKuliah
                .FirstOrDefault(m => m.Id == id && m.UserId == userId);

            if (data != null)
            {
                _context.MataKuliah.Remove(data);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
