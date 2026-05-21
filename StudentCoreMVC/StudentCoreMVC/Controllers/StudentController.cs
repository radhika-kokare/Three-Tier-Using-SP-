using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentCoreMVC.Models;

namespace StudentCoreMVC.Controllers
{
     class StudentController : Controller
    {
        private readonly AppDbContext _context;

         StudentController(AppDbContext context) => _context = context;

        // -----------------------------
        // 1. GET: Student/Index
        // -----------------------------
        async Task<IActionResult> Index()
        {
            return View(await _context.Students.ToListAsync());
        }

        private IActionResult View(object value)
        {
            throw new NotImplementedException();
        }

        // -----------------------------
        // 2. GET: Student/Create
        // -----------------------------
        IActionResult Create()
        {
            return View();
        }

        // -----------------------------
        // 2. POST: Student/Create
        // -----------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // -----------------------------
        // 3. GET: Student/Edit/5
        // -----------------------------
        async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            return View(student);
        }

        // -----------------------------
        // 3. POST: Student/Edit
        // -----------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // -----------------------------
        // 4. GET: Student/Delete/5
        // -----------------------------
        async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students
                .FirstOrDefaultAsync(m => m.Id == id);

            if (student == null) return NotFound();

            return View(student);
        }

        // -----------------------------
        // 4. POST: Student/Delete
        // -----------------------------
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // -----------------------------
        // 5. GET: Student/Details/5
        // -----------------------------
        async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students
                .FirstOrDefaultAsync(m => m.Id == id);

            if (student == null) return NotFound();

            return View(student);
        }
    }
}
