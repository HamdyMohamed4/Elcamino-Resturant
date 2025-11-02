using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResturantProject.Models
{
    public class VwItems
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string ItemName { get; set; }

        [Required]
        [StringLength(50)]
        public string TypeName { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Sale Price must be a positive value.")]
        public decimal SalePrice { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive value.")]
        public decimal Price { get; set; }

        [Range(0, 100, ErrorMessage = "Sale percentage must be between 0 and 100.")]
        public decimal Sale { get; set; }


        public string ItemImage { get; set; }

        public int Qty { get; set; }

        public decimal Total { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime OrderDate { get; set; } // Date and time of the order

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Total amount must be positive.")]
        public decimal TotalAmount { get; set; } // Total amount for the order


        [Required]
        [MaxLength(100)]
        public string Name { get; set; } // Name of the person making the reservation

        [Required]
        [EmailAddress]
        public string Email { get; set; } // Email address for the reservation

        [Required]
        [Phone]
        public string Phone { get; set; } // Phone number for the reservation

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } // Date of the reservation

        [Required]
        [DataType(DataType.Time)]
        public DateTime Time { get; set; } // Time of the reservation

        [Required]
        [Range(1, 20, ErrorMessage = "Number of people must be between 1 and 20.")]
        public int People { get; set; } // Number of people for the reservation

        [MaxLength(500)]
        public string Message { get; set; } // Additional message or notes for the reservation

        [Required]
        [MaxLength(100)] // Maximum length of 100 characters
        public string CustomerName { get; set; } // Name of the customer

        [Phone]
        [MaxLength(15)] // Maximum length for phone numbers
        public string CustomerPhone { get; set; } // Phone number of the customer

        [EmailAddress]
        [Required]
        [MaxLength(100)] // Maximum length of 100 characters
        public string CustomerEmail { get; set; } // Email address of the customer

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; } // Quantity of the item in the order

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal TotalPrice { get; set; } // Price of the item

        public int TabelNumber { get; set; }
        public int Capacity { get; set; }
        public bool IsValiable { get; set; }

    }
}
