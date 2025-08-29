using Microsoft.AspNetCore.Mvc;
using NuGet.DependencyResolver;
using RepoDemo.Models;
using RepoDemo.Repositories;

namespace RepoDemo.Controllers
{
    public class TeachersController:Controller
    {
        public readonly ITeacherRepo _repo;

        public TeachersController(ITeacherRepo repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            var getall = await _repo.GetAllAsync();
            return View(getall);
        }

        public async Task<IActionResult> Details(int id)
        {
            var detail = await _repo.GetTeacherByIdAsync(id);
            if (detail == null) { return NotFound(); }
            return View(detail);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Teacher teacher)
        {
            if (ModelState.IsValid)
            {
                await _repo.AddAsync(teacher);
                return RedirectToAction(nameof(Index));
            }
            return View(teacher);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Teacher? teach = await _repo.GetTeacherByIdAsync(id);
            if (teach == null) { return NotFound(); }
            return View(teach);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id,Teacher teacher)
        {
            if(id != teacher.Id) { return BadRequest(); }
            if (ModelState.IsValid)
            {
                await _repo.UpdateAsync(teacher);
                return RedirectToAction(nameof(Index));
            }
            return View(teacher);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
