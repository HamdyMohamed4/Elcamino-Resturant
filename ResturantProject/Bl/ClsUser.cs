using ResturantProject.Models;

namespace ResturantProject.Bl
{
   


        public interface ICustomer
        {
            public List<RegisterValidation> GetAll(int? id);
            public List<VwItems> GetAllItemsData(int? id);
            public RegisterValidation GetById(int id);
            public bool Save(RegisterValidation item, bool isNew);
            public bool Delete(int id);
            public List<RegisterValidation> GetData();


        }
        public class ClsUser : ICustomer
        {
            ConfigContext _context;
           

            // استخدم الـ Dependency Injection لتمرير الـ ConfigContext
            public ClsUser(ConfigContext context)
            {
                _context = context;
                
            }

        public List<RegisterValidation> GetAll(int? id)
        {
            try
            {
                var lstItems = _context.TbRegester.ToList();
                return lstItems;
            }
            catch
            {
                return new List<RegisterValidation>();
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

        public RegisterValidation GetById(int id)
        {
            try
            {
                var user = _context.TbRegester.FirstOrDefault(a => a.RegisterId == id);
                return user; // تأكد إن البيانات مش null
            }
            catch
            {
                return null; // إذا حصل خطأ، تأكد من التعامل معه
            }
        }



        public bool Save(RegisterValidation item,bool isNew)
            {
            using var transaction = _context.Database.BeginTransaction();
                try
                {
                    
                    if (isNew)
                    {
                        _context.TbRegester.Add(item);
                    }
                    else
                    {
                        _context.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                    }

                    _context.SaveChanges();
                     
                     transaction.Commit();
                    return true;
                }
                catch(Exception ex) 
                {
                    transaction.Rollback();
                    throw new Exception();

                    
                }
            }

            public bool Delete(int id)
            {
                try
                {
                    var category = GetById(id);
                    if (category != null)
                    {
                        _context.TbRegester.Remove(category);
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


            public List<RegisterValidation> GetData()
            {
                try
                {
                    var lstItems = _context.TbRegester.ToList();
                    return lstItems;
                }
                catch
                {
                    return new List<RegisterValidation>();
                }
            }
        }
    }

