namespace Deliverable_3___CodeLinkSolutions.Models
{
    // This class represents an employee entity in the system
    public class Employee
    {
        // Unique ID for each employee 
        public int EmployeeId { get; set; }

        // Full name of the employee
        public string FullName { get; set; }

        // Email address of the employee
        public string EmailAddress { get; set; }

        // Job title of the employee 
        public string JobTitle { get; set; }

        // Department the employee belongs to
        public string Department { get; set; }
    }
}
