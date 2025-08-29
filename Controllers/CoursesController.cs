using Microsoft.AspNetCore.Mvc;
using RepoDemo.Models;
using RepoDemo.Repositories;

namespace RepoDemo.Controllers
{
    public class CoursesController:Controller
    {
        private readonly ICourse _courseRepo;

        public CoursesController(ICourse courseRepo)
        {
            _courseRepo = courseRepo;
        }

        // GET: /Courses
        public async Task<IActionResult> Index()
        {
            var courses = await _courseRepo.GetAllAsync();
            return View(courses);
        }

        // GET: /Courses/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var course = await _courseRepo.GetByIdAsync(id);
            if (course == null)
                return NotFound();

            return View(course);
        }

        // GET: /Courses/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Courses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course)
        {
            if (ModelState.IsValid)
            {
                await _courseRepo.AddAsync(course);
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        // GET: /Courses/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _courseRepo.GetByIdAsync(id);
            if (course == null)
                return NotFound();

            return View(course);
        }

        // POST: /Courses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course course)
        {
            if (id != course.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                await _courseRepo.UpdateAsync(course);
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // GET: /Courses/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _courseRepo.GetByIdAsync(id);
            if (course == null)
                return NotFound();

            return View(course);
        }

        // POST: /Courses/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _courseRepo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
            
        }
    }
}
