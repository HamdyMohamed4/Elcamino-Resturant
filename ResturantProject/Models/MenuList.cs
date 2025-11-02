using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ResturantProject.Models
{
    public class MenuList
    {
        [Key]
        public int ItemsId { get; set; }

        
        [StringLength(100)]
        public string? ItemName { get; set; }

        
        [StringLength(50)]
        public string? TypeName { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Sale Price must be a positive value.")]
        public decimal SalePrice { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive value.")]
        public decimal Price { get; set; }

        [Range(0, 100, ErrorMessage = "Sale percentage must be between 0 and 100.")]
        public decimal? Sale { get; set; }

        
        [ValidateNever]
        public string? ItemImage { get; set; }

        [ValidateNever]
        public bool? IsImageUrl { get; set; }
        [Required]
        public int Qty { get; set; }
        [Required]
        public decimal Total { get; set; }

        public ICollection<OrderDetails> OrderDetails { get; set; } // Navigation property to OrderDetails

        public MenuList()
        {
            OrderDetails = new List<OrderDetails>();
        }
    }
}
