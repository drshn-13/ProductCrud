using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductCrud.Models
{
    [Table("RolesOFProduct")]
    public class Roles
    {
        [Key]public int RoleID { get; set; }

        public int UserID { get; set; }
        public string RolesOFUser { get; set; }
    }
}
