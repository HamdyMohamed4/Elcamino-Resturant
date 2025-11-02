using System.ComponentModel.DataAnnotations;

namespace ResturantProject.Models
{
    public class Category
    {
        [Key]
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal SalesPrice { get; set; }
    }
}
