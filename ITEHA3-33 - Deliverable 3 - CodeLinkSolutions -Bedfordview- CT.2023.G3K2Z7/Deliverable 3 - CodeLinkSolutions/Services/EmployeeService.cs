using Deliverable_3___CodeLinkSolutions.Models;
using System.Collections.Generic;
using System.Linq;

namespace Deliverable_3___CodeLinkSolutions.Services
{
    // Service layer that simulates database operations for employees
    public class EmployeeService
    {
        // In-memory storage for employees
        private readonly List<Employee> _employees = new();
        private int _nextId = 1; // Auto-increment ID for new employees

        public EmployeeService() { }

        // Retrieve all employees
        public List<Employee> GetAll() => _employees.ToList();

        // Find an employee by their ID
        public Employee GetById(int id) =>
            _employees.FirstOrDefault(e => e.EmployeeId == id);

        // Add a new employee with a unique ID
        public void Add(Employee employee)
        {
            employee.EmployeeId = _nextId++;
            _employees.Add(employee);
        }

        // Update an existing employee’s details
        public void Update(Employee updated)
        {
            var existing = GetById(updated.EmployeeId);
            if (existing != null)
            {
                existing.FullName = updated.FullName;
                existing.EmailAddress = updated.EmailAddress;
                existing.JobTitle = updated.JobTitle;
                existing.Department = updated.Department;
            }
        }

        // Remove an employee by ID
        public void Delete(int id)
        {
            var employee = GetById(id);
            if (employee != null)
                _employees.Remove(employee);
        }
    }
}
