using Microsoft.AspNetCore.Mvc;
using RepoDemo.Models;
using RepoDemo.Repositories;

namespace RepoDemo.Controllers
{
    public class EnrollmentsController:Controller
    {
        public readonly IEnrollment _repo;
        public readonly ICourse _course;
        public readonly ITeacherRepo _eacherRepo;
        public readonly IStudentRepo _studentRepo;

        public EnrollmentsController(IEnrollment repo, ICourse course, ITeacherRepo eacherRepo, IStudentRepo studentRepo)
        {
            _repo = repo;
            _course = course;
            _eacherRepo = eacherRepo;
            _studentRepo = studentRepo;
        }

        public async Task<IActionResult> Index()
        {
            var getall = await _repo.GetAllAsync();
            return View(getall);
        }

        public async Task<IActionResult> Details(int id)
        {
            var detail = await _repo.GetByIdAsync(id);
            if (detail == null) { return NotFound(); }
            return View(detail);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Students = await _studentRepo.GetAllStudentsAsync();
            ViewBag.Courses = await _course.GetAllAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Enrollment enrollment)
        {
            if (ModelState.IsValid)
            {
                await _repo.AddEnroll(enrollment);
                return RedirectToAction(nameof(Index));
            }
            return View(enrollment);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Enrollment? en = await _repo.GetByIdAsync(id);
            if (en == null) { return NotFound(); }

            ViewBag.Students = await _studentRepo.GetAllStudentsAsync();
            ViewBag.Courses = await _course.GetAllAsync();

            return View(en);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id,Enrollment enrollment)
        {
            if (id != enrollment.Enrollid)
                return BadRequest();

            if (ModelState.IsValid)
            {
                await _repo.UpdateAsync(enrollment);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Students = await _studentRepo.GetAllStudentsAsync();
            ViewBag.Courses = await _course.GetAllAsync();

            return View(enrollment);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
