using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ResturantProject.Models
{
    public class OrderDetails
    {


        [Key]  // تحديد أن هذا هو الـ Primary Key
        public int OrderDetailsId { get; set; }  // معرف التفصيل الفريد

        // المفتاح الأجنبي الذي يربط تفاصيل الطلب بالطلب
         // تحديد المفتاح الأجنبي
        public int OrderId { get; set; }
       
        public int MenuListId { get; set; }
        public Orders Order { get; set; }

        [StringLength(50)]
        public string? TypeName { get; set; }
        [Required]
        
        public decimal Total { get; set; }

        [ValidateNever]
        public string? ItemImage { get; set; }

        
        
        public DateTime? OrderDate { get; set; }
        public string ItemName { get; set; }// التنقل من تفاصيل الطلب إلى الطلب

        // المفتاح الأجنبي الذي يربط تفاصيل الطلب بالعنصر في القائمة
        [ForeignKey("Items")]  // تحديد المفتاح الأجنبي
        public int ItemsId { get; set; }
        // التنقل من تفاصيل الطلب إلى العنصر في القائمة

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]  // التحقق من أن الكمية أكبر من صفر
        public int Quantity { get; set; }  // الكمية المطلوبة من العنصر

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]  // التحقق من أن السعر أكبر من صفر
        public decimal Price { get; set; }  // سعر العنصر في الطلب

        public MenuList MenuList { get; set; }
        

       




    }
}
