using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResturantProject.Models
{
    public class Orders
    {
        [Key]
        public int OrderId { get; set; } // Primary Key for the Orders table

        public string UserId { get; set; }

        public string UserEmail { get; set; }
        public string UserName { get; set; }


        [Required]
        public string OrderName { get; set; }
        
        public DateTime? OrderDate { get; set; } // Date and time of the order
        [Required]
        [DataType(DataType.DateTime)]
        public DateTime DeliveryDate { get; set; }

        public string? Country {  get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }


        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Total amount must be positive.")]
        public decimal TotalAmount { get; set; } // Total amount for the order

        // Navigation property to represent the relationship with Customer


        public ICollection<OrderDetails> OrderDetails { get; set; } // Navigation property to OrderDetails

        public Orders()
        {
            OrderDetails = new List<OrderDetails>();
        }
    }
}

