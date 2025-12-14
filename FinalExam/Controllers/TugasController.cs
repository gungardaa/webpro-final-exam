using FinalExam.Data;
using FinalExam.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinalExam.Controllers
{
    public class TugasController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public TugasController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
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

            var data = _context.Tugas
                .Include(t => t.MataKuliah)
                .Where(t => t.MataKuliah.UserId == userId)
                .ToList();

            return View(data);
        }

        public IActionResult Create()
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Auth");

            ViewBag.MataKuliah = _context.MataKuliah
                .Where(m => m.UserId == userId)
                .Select(m => new SelectListItem
                {
                    Value = m.Id.ToString(),
                    Text = m.KodeMatkul + " - " + m.NamaMatkul
                })
                .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(IFormFile uploadedFile)
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var tugas = new Tugas
            {
                MataKuliahId = int.Parse(Request.Form["MataKuliahId"]),
                JudulTugas = Request.Form["JudulTugas"],
                Deskripsi = Request.Form["Deskripsi"],
                Deadline = DateTime.Parse(Request.Form["Deadline"]),
                Status = Request.Form["Status"],
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            if (uploadedFile != null && uploadedFile.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsDir);

                var fileName = Guid.NewGuid() + Path.GetExtension(uploadedFile.FileName);
                var savePath = Path.Combine(uploadsDir, fileName);

                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    uploadedFile.CopyTo(stream);
                }

                tugas.FilePath = "/uploads/" + fileName;
            }
            else
            {
                tugas.FilePath = "";
            }

            _context.Tugas.Add(tugas);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var tugas = _context.Tugas
                .FirstOrDefault(t => t.Id == id && t.MataKuliah.UserId == userId);

            if (tugas == null)
                return NotFound();

            ViewBag.MataKuliah = _context.MataKuliah
                .Where(m => m.UserId == userId)
                .Select(m => new SelectListItem
                {
                    Value = m.Id.ToString(),
                    Text = m.KodeMatkul + " - " + m.NamaMatkul
                })
                .ToList();

            return View(tugas);
        }

        [HttpPost]
        public IActionResult Edit(Tugas tugas, IFormFile uploadedFile)
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var data = _context.Tugas
                .FirstOrDefault(t => t.Id == tugas.Id && t.MataKuliah.UserId == userId);

            if (data == null)
                return NotFound();

            if (uploadedFile != null && uploadedFile.Length > 0)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(uploadedFile.FileName);
                var savePath = Path.Combine(_env.WebRootPath, "uploads", fileName);

                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    uploadedFile.CopyTo(stream);
                }

                data.FilePath = "/uploads/" + fileName;
            }

            data.JudulTugas = tugas.JudulTugas;
            data.Deskripsi = tugas.Deskripsi;
            data.Deadline = tugas.Deadline;
            data.Status = tugas.Status;
            data.MataKuliahId = tugas.MataKuliahId;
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

            var tugas = _context.Tugas
                .FirstOrDefault(t => t.Id == id && t.MataKuliah.UserId == userId);

            if (tugas != null)
            {
                _context.Tugas.Remove(tugas);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
