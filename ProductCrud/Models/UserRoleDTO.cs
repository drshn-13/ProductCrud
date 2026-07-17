using System.ComponentModel.DataAnnotations;

namespace ProductCrud.Models
{
    public class UserRoleDTO
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string Passwords { get; set; }
        public int RoleID { get; set; }
        public string RolesOFUser { get; set; }
    }
}
