using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MainApp.Models;

namespace MainApp.Controllers
{
    public class ModulesController : Controller
    {
        private readonly EduPhoriaSystemContext _context;

        public ModulesController(EduPhoriaSystemContext context)
        {
            _context = context;
        }

        // GET: Modules
        public async Task<IActionResult> Index()
        {
            var eduPhoriaSystemContext = _context.Modules.Include(m => m.Course);
            return View(await eduPhoriaSystemContext.ToListAsync());
        }

        // GET: Modules/Details
        public async Task<IActionResult> Details(int? moduleId, int? courseId)
        {
            if (moduleId == null || courseId == null)
            {
                return NotFound();
            }

            var module = await _context.Modules
                .Include(m => m.Course)
                .FirstOrDefaultAsync(m => m.ModuleId == moduleId && m.CourseId == courseId);
            if (module == null)
            {
                return NotFound();
            }

            return View(module);
        }

        // GET: Modules/Create
        public IActionResult Create()
        {
            // Populate the dropdown with course names
            ViewData["CourseId"] = new SelectList(_context.Course.ToList(), "CourseId", "Title");
            return View();
        }

        // POST: Modules/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CourseId,Title,Difficulty,ContentUrl")] Module module)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    module.ModuleId = 0; // Ensure EF treats this as a new entry
                    _context.Add(module);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error creating module: {ex.Message}");
                }
            }

            // Repopulate the dropdown if validation fails
            ViewData["CourseId"] = new SelectList(_context.Course.ToList(), "CourseId", "Title", module.CourseId);
            return View(module);
        }

        // GET: Modules/Edit
        public async Task<IActionResult> Edit(int? moduleId, int? courseId)
        {
            if (moduleId == null || courseId == null)
            {
                return NotFound();
            }

            var module = await _context.Modules.FindAsync(moduleId, courseId);
            if (module == null)
            {
                return NotFound();
            }

            ViewData["CourseId"] = new SelectList(_context.Course.ToList(), "CourseId", "Title", module.CourseId);
            return View(module);
        }

        // POST: Modules/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int moduleId, int courseId, [Bind("ModuleId,CourseId,Title,Difficulty,ContentUrl")] Module module)
        {
            if (moduleId != module.ModuleId || courseId != module.CourseId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(module);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ModuleExists(module.ModuleId, module.CourseId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CourseId"] = new SelectList(_context.Course.ToList(), "CourseId", "Title", module.CourseId);
            return View(module);
        }

        // GET: Modules/Delete
        public async Task<IActionResult> Delete(int? moduleId, int? courseId)
        {
            if (moduleId == null || courseId == null)
            {
                return NotFound();
            }

            var module = await _context.Modules
                .Include(m => m.Course)
                .FirstOrDefaultAsync(m => m.ModuleId == moduleId && m.CourseId == courseId);
            if (module == null)
            {
                return NotFound();
            }

            return View(module);
        }

        // POST: Modules/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int moduleId, int courseId)
        {
            var module = await _context.Modules.FindAsync(moduleId, courseId);
            if (module != null)
            {
                _context.Modules.Remove(module);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ModuleExists(int moduleId, int courseId)
        {
            return _context.Modules.Any(e => e.ModuleId == moduleId && e.CourseId == courseId);
        }
    }
}