using ResturantProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ResturantProject.Bl
{
    public interface ICategory
    {
        List<Category> GetAll();
        List<Category> GetAllItemsData(int? id);
        Category? GetById(int id);
        bool Save(Category item);
        bool Delete(int id);
    }

    public class ClsCategory : ICategory
    {
        ConfigContext _context;

        // استخدم Dependency Injection لتمرير ConfigContext
        public ClsCategory(ConfigContext context)
        {
            _context = context;
        }

        public List<Category> GetAll()
        {
            try
            {
                var lstItems = _context.TbCategory.ToList();
                return lstItems;
            }
            catch (Exception ex)
            {
                // قم بتسجيل الخطأ هنا (مثلاً باستخدام log)
                return new List<Category>();
            }
        }

        public List<Category> GetAllItemsData(int? id)
        {
            try
            {
                return _context.TbCategory.ToList();
            }
            catch (Exception ex)
            {
                // قم بتسجيل الخطأ هنا (مثلاً باستخدام log)
                return new List<Category>();
            }
        }

        public Category GetById(int id)
        {
            try
            {
                var category = _context.TbCategory.FirstOrDefault(a => a.ItemId == id);
                return category;
            }
            catch (Exception ex)
            {
                // قم بتسجيل الخطأ هنا (مثلاً باستخدام log)
                return new Category();
            }
        }

        public bool Save(Category category)
        {
            try
            {
                if (category.ItemId == 0)
                {
                    _context.TbCategory.Add(category);
                }
                else
                {
                    _context.Entry(category).State = EntityState.Modified;
                }

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                // قم بتسجيل الخطأ هنا (مثلاً باستخدام log)
                return false;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                var category = GetById(id);
                if (category == null)
                {
                    return false;  // إذا لم يتم العثور على العنصر
                }

                _context.TbCategory.Remove(category);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                // قم بتسجيل الخطأ هنا (مثلاً باستخدام log)
                return false;
            }
        }
    }
}


