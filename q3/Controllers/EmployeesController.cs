using Microsoft.AspNetCore.Mvc;
using q3.Models;

namespace q3.Controllers
{
    public class EmployeesController : Controller
    {
        static List<Employee> employees = new List<Employee>();

        public IActionResult Index()
        {
            return View(employees);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            employee = employee with
            {
                employeeid = employees.Count + 1
            };

            employees.Add(employee);

            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var employee = employees.FirstOrDefault(e => e.employeeid == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        public IActionResult Edit(int id)
        {
            var employee = employees.FirstOrDefault(e => e.employeeid == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        [HttpPost]
        public IActionResult Edit(int id, Employee employee)
        {
            var oldEmployee = employees.FirstOrDefault(e => e.employeeid == id);

            if (oldEmployee == null)
            {
                return NotFound();
            }

            var index = employees.IndexOf(oldEmployee);

            employee = employee with
            {
                employeeid = id
            };

            employees[index] = employee;

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var employee = employees.FirstOrDefault(e => e.employeeid == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var employee = employees.FirstOrDefault(e => e.employeeid == id);

            if (employee != null)
            {
                employees.Remove(employee);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Search(EmployeeSearch search)
        {
            var result = employees.Where(e =>
                (string.IsNullOrEmpty(search.name) ||
                 e.name.Contains(search.name, StringComparison.OrdinalIgnoreCase)) &&

                (string.IsNullOrEmpty(search.department) ||
                 e.department.Contains(search.department, StringComparison.OrdinalIgnoreCase)) &&

                (string.IsNullOrEmpty(search.designation) ||
                 e.designation.Contains(search.designation, StringComparison.OrdinalIgnoreCase)) &&

                (string.IsNullOrEmpty(search.city) ||
                 e.city.Contains(search.city, StringComparison.OrdinalIgnoreCase))
            ).ToList();

            return View("Index", result);
        }
    }
}