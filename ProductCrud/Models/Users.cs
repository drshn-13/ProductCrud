using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductCrud.Models
{
    [Table("UsersOFProduct")]
    public class Users
    {
        [Key] public int UserID { get; set; }
        public string  UserName { get; set; }
        public string  UserEmail { get; set; }
        public string  Passwords { get; set; }
    }
}
