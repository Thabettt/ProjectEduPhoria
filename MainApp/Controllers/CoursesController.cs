using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MainApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MainApp.Controllers
{
    public class CoursesController : Controller
    {
        private readonly EduPhoriaSystemContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CoursesController(EduPhoriaSystemContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Courses
        public async Task<IActionResult> Index()
        {
            return View(await _context.Course.ToListAsync());
        }

        // GET: Courses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Course
                .FirstOrDefaultAsync(m => m.CourseId == id);
            if (course == null)
            {
                return NotFound();
            }

            return View("Details", course);
        }

        // GET: Courses/Enroll
        [Authorize(Roles = "Learner")]
        public async Task<IActionResult> Enroll()
        {
            var courses = await _context.Course.ToListAsync();
            return View(courses);
        }

        // POST: Courses/Enroll/5
        [HttpPost]
        [Authorize(Roles = "Learner")]
        public async Task<IActionResult> Enroll(int id)
        {
           var learnerIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
if (!int.TryParse(learnerIdString, out int learnerId))
{
    return BadRequest("Invalid learner ID.");
}

var learner = await _context.Learners.FirstOrDefaultAsync(l => l.LearnerId == learnerId);

if (learner == null)
{
    return NotFound();
}

            var enrollment = new CourseEnrollment
            {
                CourseId = id,
                LearnerId = learner.LearnerId, // Use LearnerId from the Learner entity
                EnrollmentDate = DateTime.Now,
                Status = "In Progress"
            };

            _context.CourseEnrollment.Add(enrollment);
            await _context.SaveChangesAsync();

            TempData["Message"] = "You have successfully enrolled in the course!";
            return RedirectToAction(nameof(Index));
        }

        // Restrict Create, Edit, and Delete actions to Admins and Instructors
        [Authorize(Roles = "Admin,Instructor")]
        public IActionResult Create()
        {
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Create([Bind("CourseId,Title,Description")] Course course)
        {
            if (ModelState.IsValid)
            {
                _context.Add(course);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View("Create", course);
        }

        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Course.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }
            return View("Edit", course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Edit(int id, [Bind("CourseId,Title,Description")] Course course)
        {
            if (id != course.CourseId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(course);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CourseExists(course.CourseId))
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
            return View("Edit", course);
        }

        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Course
                .FirstOrDefaultAsync(m => m.CourseId == id);
            if (course == null)
            {
                return NotFound();
            }

            return View("Delete", course);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Course.FindAsync(id);
            _context.Course.Remove(course);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CourseExists(int id)
        {
            return _context.Course.Any(e => e.CourseId == id);
        }
    }
}