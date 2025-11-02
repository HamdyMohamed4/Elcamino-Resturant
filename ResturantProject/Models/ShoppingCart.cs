using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResturantProject.Models
{
    public class ShoppingCart
    {
        [Key]
        public int Id { get; set; }
        public List<ShoppingCartItems> lstItems { get; set; }
        public List<MenuList> lstMenu { get; set; }
        public List<OrderDetails> lstOrderDetails { get; set; }

        
        

        public Orders Orders { get; set; }
        public decimal TotalPrice { get; set; }
        public ShoppingCart() 
        {
            lstItems = new List<ShoppingCartItems>();
            lstMenu = new List<MenuList>();
            lstOrderDetails = new List<OrderDetails>();
            Orders = new Orders();
            
            
            
           
        }
    }
}
