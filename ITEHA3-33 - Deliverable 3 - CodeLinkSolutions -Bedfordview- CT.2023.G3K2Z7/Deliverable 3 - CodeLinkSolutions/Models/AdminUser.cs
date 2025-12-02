namespace Deliverable_3___CodeLinkSolutions.Models
{
    // Represents an admin user who can log into the system
    public class AdminUser
    {
        // Username for login
        public string Username { get; set; }

        // Password for login (in real projects, store securely with hashing)
        public string Password { get; set; }
    }
}
