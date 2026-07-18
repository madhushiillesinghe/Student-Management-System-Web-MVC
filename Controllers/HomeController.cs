using Microsoft.AspNetCore.Mvc;
using WebApplication_MVC.Data;

namespace WebApplication_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly DbHelper _db;

        public HomeController(DbHelper db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            // Dashboard statistics
            var students = _db.GetStudents();
            var exams = _db.GetExams();

            ViewBag.TotalStudents = students.Count;
            ViewBag.TotalExams = exams.Count;
            ViewBag.AverageScore = exams.Any() ? exams.Average(e => e.Score) : 0;
            ViewBag.RecentStudents = students.OrderByDescending(s => s.Id).Take(5).ToList();

            return View();
        }
    }
}