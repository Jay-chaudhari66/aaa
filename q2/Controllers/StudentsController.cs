using Microsoft.AspNetCore.Mvc;
using q2.Models;

namespace Q2.Controllers
{
    public class StudentsController : Controller
    {
        static List<Student> students = new List<Student>()
        {
            new Student { studentId = 1, name = "jay", course = "msc it", age = 23 },
            new Student { studentId = 2, name = "rahul", course = "bca", age = 22 },
            new Student { studentId = 3, name = "amit", course = "bsc it", age = 21 }
        };

        public IActionResult Index()
        {
            return View(students);
        }

        public IActionResult Details(int id)
        {
            var student = students.FirstOrDefault(x => x.studentId == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                student.studentId = students.Count == 0 ? 1 : students.Max(x => x.studentId) + 1;
                students.Add(student);

                return RedirectToAction(nameof(Index));
            }

            return View(student);
        }

        public IActionResult Edit(int id)
        {
            var student = students.FirstOrDefault(x => x.studentId == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Student student)
        {
            if (id != student.studentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var oldStudent = students.FirstOrDefault(x => x.studentId == id);

                if (oldStudent == null)
                {
                    return NotFound();
                }

                oldStudent.name = student.name;
                oldStudent.course = student.course;
                oldStudent.age = student.age;

                return RedirectToAction(nameof(Index));
            }

            return View(student);
        }

        public IActionResult Delete(int id)
        {
            var student = students.FirstOrDefault(x => x.studentId == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = students.FirstOrDefault(x => x.studentId == id);

            if (student != null)
            {
                students.Remove(student);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}