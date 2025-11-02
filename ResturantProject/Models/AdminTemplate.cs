namespace ResturantProject.Models
{
    public class AdminTemplate
    {
        public List<MenuList> MenuLists {  get; set; }
        public MenuList Product { get; set; }
        public List<RegisterValidation> lstUsers { get; set; }
        public RegisterValidation User { get; set; }
        public List<MessagesTable> lstAdmin { get; set; }
        public MessagesTable Admin { get; set; }

        public List<OrderDetails> lstDetails { get; set; }
        public OrderDetails orderDetail { get; set; }
        public List<Orders> lstOrders { get; set; }
        public Orders Order { get; set; }

        public AdminTemplate() 
        {
            MenuLists = new List<MenuList>();
            Product = new MenuList();
            User = new RegisterValidation();
            lstUsers = new List<RegisterValidation>();
            lstAdmin = new List<MessagesTable>();
            Admin =new MessagesTable();
            lstDetails=new List<OrderDetails>();
            lstOrders=new List<Orders>();
            Order=new Orders();
            orderDetail=new OrderDetails();
        }
    }
}
