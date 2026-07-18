using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication_MVC.Data;
using WebApplication_MVC.Models;

namespace WebApplication_MVC.Controllers
{
    public class ExamController : Controller
    {
        private readonly DbHelper _db;

        public ExamController(DbHelper db)
        {
            _db = db;
        }

        // GET: Exam
        public IActionResult Index()
        {
            var exams = _db.GetExams();
            return View(exams);
        }

        // GET: Exam/Details/5
        public IActionResult Details(int id)
        {
            var exam = _db.GetExamById(id);
            if (exam == null || exam.Id == 0)
                return NotFound();
            return View(exam);
        }

        // GET: Exam/Create
        public IActionResult Create()
        {
            ViewBag.StudentList = new SelectList(_db.GetAllStudents(), "Id", "Name");
            return View();
        }

        // POST: Exam/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Exam exam)
        {
            if (ModelState.IsValid)
            {
                _db.InsertExam(exam);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.StudentList = new SelectList(_db.GetAllStudents(), "Id", "Name", exam.StudentId);
            return View(exam);
        }

        // GET: Exam/Edit/5
        public IActionResult Edit(int id)
        {
            var exam = _db.GetExamById(id);
            if (exam == null || exam.Id == 0)
                return NotFound();
            ViewBag.StudentList = new SelectList(_db.GetAllStudents(), "Id", "Name", exam.StudentId);
            return View(exam);
        }

        // POST: Exam/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Exam exam)
        {
            if (id != exam.Id)
                return NotFound();
            if (ModelState.IsValid)
            {
                _db.UpdateExam(exam);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.StudentList = new SelectList(_db.GetAllStudents(), "Id", "Name", exam.StudentId);
            return View(exam);
        }

        // GET: Exam/Delete/5
        public IActionResult Delete(int id)
        {
            var exam = _db.GetExamById(id);
            if (exam == null || exam.Id == 0)
                return NotFound();
            return View(exam);
        }

        // POST: Exam/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _db.DeleteExam(id);
            return RedirectToAction(nameof(Index));
        }
    }
}