using System;

namespace RT_Solution.Model
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; } // Only used for Create, or Update if changing
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Department { get; set; }
        public int? RoleId { get; set; }
        public int? CompanyId { get; set; }
        public int? ShopId { get; set; }
        public bool IsActive { get; set; }
    }
}
