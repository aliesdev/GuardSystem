using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GS.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!; // هش‌شده
        public string FullName { get; set; } = null!;
        public string Role { get; set; } = null!; // Admin, Supervisor, Guard, Secretariat, Normal
        public string? DepartmentCode { get; set; }
    }
}
