using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductCrud.Models
{
    [Table("Products")]
    public class Products
    {
        [Key]public int ProductID { get; set; }

        public string ProductName { get; set; }
        public string ProductDes { get; set; }
        public int ProductPrice { get; set; }
        public DateOnly PakDate { get; set; }
        public DateOnly ExpDate { get; set; }
    }
}
