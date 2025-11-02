using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace ResturantProject.Models
{
    public class ConfigContext : IdentityDbContext<IdentityUser>
    {
        public ConfigContext(DbContextOptions<ConfigContext> options) : base(options)
        {
        }

        public virtual DbSet<Category> TbCategory { get; set; }
        public virtual DbSet<MenuList> TbMenus { get; set; }
        public virtual DbSet<ShoppingCart> TbShopCart { get; set; }
        public virtual DbSet<ShoppingCartItems> TbShoppingCartItem { get; set; }
      
        public virtual DbSet<Orders> TbOrders { get; set; }
 
        public virtual DbSet<OrderDetails> TbOrderDetails { get; set; }
        public virtual DbSet<VwItems> VwMenuItems { get; set; }
        public virtual DbSet<RegisterValidation> TbRegester { get; set; }
        public virtual DbSet<ProfilePhoto> TbPhoto { get; set; }
        public virtual DbSet<MessagesTable> TbMessages { get; set; }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<string>().HaveMaxLength(400);
            configurationBuilder.Properties<decimal>().HaveColumnType("decimal(8,2)");
            configurationBuilder.Properties<DateTime>().HaveColumnType("DateTime");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<OrderDetails>(entity =>
            {
                entity.HasOne(od => od.Order)
                      .WithMany(o => o.OrderDetails)
                      .HasForeignKey(od => od.OrderId)
                      .OnDelete(DeleteBehavior.Cascade); // حذف تفاصيل الطلب عند حذف الطلب
            });

            // العلاقة بين OrderDetails و MenuList
            modelBuilder.Entity<OrderDetails>(entity =>
            {
                entity.HasOne(od => od.MenuList)
                      .WithMany(ml => ml.OrderDetails)
                      .HasForeignKey(od => od.MenuListId)
                      .OnDelete(DeleteBehavior.Restrict); // منع حذف العنصر لو مرتبط بتفاصيل طلب
            });



            //============================================================================================================



            // ======================================================================================================================================



            //=======================================================================================================================


            modelBuilder.Entity<VwItems>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("VwMenuItems");
            });








        }
    }
}

