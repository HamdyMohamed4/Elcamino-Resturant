namespace ResturantProject.Models
{
    public class VwHomePage
    {
        public List<VwItems> lstAllItems { get; set; }
        public List<VwItems> lstRecomendedItems { get; set; }
        public List<VwItems> lstNewItems { get; set; }
        public List<VwItems> lstFreeItems { get; set; }
        public List<MenuList> lstMenuItems { get; set; }
        public List<MenuList> lstRice { get; set; }
        public List<MenuList> lstPizza { get; set; }
        public List<MenuList> lstBurgers { get; set; }
        public List<MenuList> lstSalads { get; set; }
        public List<MenuList> lstApitizars { get; set; }
        public List<MenuList> lstChicken { get; set; }
        public List<MenuList> lstDesrets { get; set; }
        public List<MenuList> lstSoups { get; set; }

        public RegisterValidation regesters { get; set; }
        public List<RegisterValidation> Items { get; set; }

     
        public List<OrderDetails> lstOrders { get; set; }
        public Orders objOrder {  get; set; }
        public decimal TotalPrice { get; set; }


        public VwHomePage()
        {
            lstAllItems = new List<VwItems>();
            lstFreeItems = new List<VwItems>();
            lstRecomendedItems = new List<VwItems>();
            lstNewItems = new List<VwItems>();
            lstMenuItems = new List<MenuList>();
            regesters = new RegisterValidation();
            Items = new List<RegisterValidation>();
          
            lstOrders=new List<OrderDetails>();
            objOrder = new Orders();
        }
    }
}

