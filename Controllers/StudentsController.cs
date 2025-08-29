using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RepoDemo.Models;
using RepoDemo.Repositories;


namespace RepoDemo.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentRepo _repo;

        public StudentsController(IStudentRepo repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            var getall = await _repo.GetAllStudentsAsync();
            return View(getall);
        }

        public async Task<IActionResult> Details(int id)
        {
            var detail = await _repo.GetStudentByIdAsync(id);
            if (detail == null) { return NotFound(); }
            return View(detail);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                await _repo.AddAsync(student);
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        public async Task<IActionResult> Edit(int id)
        {
            Student? st = await _repo.GetStudentByIdAsync(id);
            if (st == null) { return NotFound(); }
            return View(st);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id,Student student)
        {
            if (id != student.Id) { return BadRequest(); }
            if (ModelState.IsValid)
            {
                await _repo.UpdateAsync(student);
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _repo.GetStudentByIdAsync(id);
            if (student == null) return NotFound();
            return View(student); // Shows confirmation page
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }

}
