using Microsoft.AspNetCore.Mvc;
using Deliverable_3___CodeLinkSolutions.Models;
using Deliverable_3___CodeLinkSolutions.Services;
using Deliverable_3___CodeLinkSolutions.Attributes;

namespace Deliverable_3___CodeLinkSolutions.Controllers
{
    // Restricts access to only authorized admin users
    [AdminAuthorize]
    public class EmployeeController : Controller
    {
        private readonly EmployeeService _service;

        // Dependency injection for EmployeeService
        public EmployeeController(EmployeeService service)
        {
            _service = service;
        }

        // Displays the list of employees
        public IActionResult Index()
        {
            var employees = _service.GetAll();
            return View(employees);
        }

        // Show form to create a new employee
        public IActionResult Create() => View();

        // Save new employee details
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _service.Add(employee);
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        // Show form to edit an existing employee
        public IActionResult Edit(int id)
        {
            var employee = _service.GetById(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        // Save updated employee details
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _service.Update(employee);
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        // Confirm employee deletion
        public IActionResult Delete(int id)
        {
            var employee = _service.GetById(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        // Final deletion after confirmation
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
