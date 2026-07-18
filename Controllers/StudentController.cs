using Microsoft.AspNetCore.Mvc;
using WebApplication_MVC.Data;
using WebApplication_MVC.Models;

namespace WebApplication_MVC.Controllers
{
    public class StudentController : Controller
    {
        private readonly DbHelper _db;

        public StudentController(DbHelper db)
        {
            _db = db;
        }

        // GET: Student
        public IActionResult Index(string searchString)
        {
            var students = string.IsNullOrEmpty(searchString)
                           ? _db.GetStudents()
                           : _db.Search(searchString);
            ViewData["CurrentFilter"] = searchString;
            return View(students);
        }

        // GET: Student/Details/5
        public IActionResult Details(int id)
        {
            var student = _db.GetStudentById(id);
            if (student == null || student.Id == 0)
                return NotFound();
            return View(student);
        }

        // GET: Student/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Student/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _db.Insert(student);
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Student/Edit/5
        public IActionResult Edit(int id)
        {
            var student = _db.GetStudentById(id);
            if (student == null || student.Id == 0)
                return NotFound();
            return View(student);
        }

        // POST: Student/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Student student)
        {
            if (id != student.Id)
                return NotFound();
            if (ModelState.IsValid)
            {
                _db.Update(student);
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Student/Delete/5
        public IActionResult Delete(int id)
        {
            var student = _db.GetStudentById(id);
            if (student == null || student.Id == 0)
                return NotFound();
            return View(student);
        }

        // POST: Student/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _db.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}