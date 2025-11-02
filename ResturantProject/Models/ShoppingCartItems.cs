using System.ComponentModel.DataAnnotations;

namespace ResturantProject.Models
{
    public class ShoppingCartItems
    {
        [Key]
        public int ItemsId { get; set; }
        public string ItemName { get; set; }
        public string ItemImage { get; set; }
        public decimal Price { get; set; }
        public int Qty { get; set; }
        public decimal Total { get; set; }
        public decimal SalePrice { get; set; }
        public string TypeName {  get; set; }
        public decimal sale { get; set; }


    }
}
