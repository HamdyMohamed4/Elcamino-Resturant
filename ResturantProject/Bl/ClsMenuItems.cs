using ResturantProject.Models;

namespace ResturantProject.Bl
{
    public interface IMenus
    {
        public List<MenuList> GetAll(int? id);
        public List<VwItems> GetAllItemsData(int? id);
        public MenuList GetById(int id);
        public bool Save(MenuList category);
        public bool Delete(int id);
        public List<MenuList> GetData();
        public List<MenuList> GetItemsByType(string typeName);


    }
    public class ClsMenuItems : IMenus
    {
        ConfigContext _context;

        // استخدم الـ Dependency Injection لتمرير الـ ConfigContext
        public ClsMenuItems(ConfigContext context)
        {
            _context = context;
        }

        public List<MenuList> GetItemsByType(string typeName)
        {
            try
            {
                // فلترة البيانات حسب النوع
                var filteredItems = _context.TbMenus.Where(item => item.TypeName == typeName).ToList();

                return filteredItems;
            }
            catch
            {
                return new List<MenuList>(); // في حالة حدوث خطأ، نرجع قائمة فارغة
            }
        }


        public List<MenuList> GetAll(int? id )
        {
            try
            {
                var lstItems = _context.TbMenus.ToList();
                return lstItems;
            }
            catch
            {
                return new List<MenuList>();
            }
        }

        public List<VwItems> GetAllItemsData(int? id)
        {
            try
            {
                
                var LstMenuItems = _context.VwMenuItems.ToList();
                return LstMenuItems;
            }
            catch
            {
                return new List<VwItems>();
            }
        }

        public MenuList GetById(int id)
        {
            try
            {
                return _context.TbMenus.FirstOrDefault(a => a.ItemsId == id);
            }
            catch
            {
                return null; // إذا حدث خطأ أو لم يتم العثور على العنصر
            }
        }


        public bool Save(MenuList category)
        {
            try
            {
                if (category.ItemsId == 0)
                {
                    _context.TbMenus.Add(category);
                }
                else
                {
                    _context.Entry(category).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                }

                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                var category = GetById(id);
                if (category != null)
                {
                    _context.TbMenus.Remove(category);
                    _context.SaveChanges();
                    return true;
                }
                return false; // إذا لم يتم العثور على العنصر
            }
            catch
            {
                return false;
            }
        }


        public List<MenuList> GetData()
        {
            try
            {
                var lstItems = _context.TbMenus.ToList();
                return lstItems;
            }
            catch
            {
                return new List<MenuList>();
            }
        }
    }
}





