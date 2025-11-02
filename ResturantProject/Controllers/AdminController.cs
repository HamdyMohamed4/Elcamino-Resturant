using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResturantProject.Bl;
using ResturantProject.Models;

namespace ResturantProject.Controllers
{
    public class AdminController : Controller
    {
        IMenus oClsItems;
        ICustomer oClsCustomer;
        UserManager<IdentityUser> _userManger;
        SignInManager<IdentityUser> _signInManager;
        private readonly ConfigContext _context;

        public AdminController(ICustomer Customer,IMenus menus,
            UserManager<IdentityUser> userManger,
            SignInManager<IdentityUser> signInManager,
            ConfigContext context)
        {
            _userManger = userManger;
            _signInManager = signInManager;
            _context = context;
            oClsCustomer = Customer;
            oClsItems = menus;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Admin()
        {
            // جلب المستخدم الحالي
            var user = await _userManger.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("LoginPage"); // لو المستخدم مش موجود
            }

            // إنشاء نموذج AdminTemplate
            var adminTemplate = new AdminTemplate
            {
                // جلب قائمة المستخدمين
                lstUsers = _context.TbRegester.ToList(),

                // جلب بيانات المستخدم الحالي
                User = _context.TbRegester.FirstOrDefault(u => u.Email == user.Email),

                // جلب قائمة الرسائل
                lstAdmin = _context.TbMessages.ToList(),

                // جلب بيانات الرسالة للمستخدم الحالي
                Admin = _context.TbMessages.FirstOrDefault(u => u.Email == user.Email),

                // جلب قائمة المنتجات
                MenuLists = _context.TbMenus.ToList(),

                // إعداد منتج افتراضي
                Product = new MenuList()
            };

            if (adminTemplate.User == null || adminTemplate.Admin == null)
            {
                return NotFound(); // لو البيانات مش موجودة
            }

            return View(adminTemplate);
        }

        //public async Task<IActionResult> Users()
        //{
        //    // التحقق من المستخدم الحالي
        //    var currentUser = await _userManger.GetUserAsync(User);
        //    if (currentUser == null)
        //    {
        //        return RedirectToAction("LoginPage"); // إعادة التوجيه إذا لم يكن المستخدم مسجل دخول
        //    }

        //    // جلب كل المستخدمين من قاعدة البيانات
        //    var allUsers = await _context.TbRegester
        //        .Select(user => new RegisterValidation
        //        {
        //            UserName = user.UserName,
        //            Email = user.Email,
        //            CreatedAt = user.CreatedAt,
        //            Country = user.Country,
        //            Phone = user.Phone,
        //            Gender = user.Gender,
        //            ProfilePicture = user.ProfilePicture
        //        }).ToListAsync();

        //    // إرسال البيانات إلى الـ View
        //    return View(allUsers);
        //}


        public async Task<IActionResult> Users()
        {
            // جلب المستخدم الحالي من UserManager
            var currentUser = await _userManger.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("LoginPage"); // إعادة التوجيه إذا لم يكن المستخدم مسجل دخول
            }

            // جلب المستخدم الحالي من قاعدة البيانات
            var currentUserFromDb = _context.TbRegester.FirstOrDefault(u => u.Email == currentUser.Email);

            // جلب كل المستخدمين من قاعدة البيانات مع استثناء المستخدم الحالي
            var allUsers = await _context.TbRegester
                .Where(user => user.Email != currentUser.Email) // استثناء المستخدم الحالي
                .Select(user => new RegisterValidation
                {
                    UserName = user.UserName,
                    Email = user.Email,
                    CreatedAt = user.CreatedAt,
                    Country = user.Country,
                    Phone = user.Phone,
                    Gender = user.Gender,
                    ProfilePicture = user.ProfilePicture // جلب الصورة الشخصية
                }).ToListAsync();

            // جلب الرسائل الخاصة بكل مستخدم
            var allMessages = await _context.TbMessages.ToListAsync();

            // إرسال البيانات إلى الـ View
            return View(new AdminTemplate
            {
                lstUsers = allUsers,
                lstAdmin = allMessages,
                User = currentUserFromDb,
            });
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAccount(string email)
        {
            // التحقق من صحة البريد الإلكتروني
            if (string.IsNullOrEmpty(email))
            {
                TempData["ErrorMessage"] = "Invalid email address.";
                return RedirectToAction("Users");
            }

            // جلب المستخدم الحالي
            var currentUser = await _userManger.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("LoginPage", "User");
            }

            // التحقق إذا كان البريد الإلكتروني يخص المستخدم الحالي
            if (currentUser.Email == email)
            {
                TempData["ErrorMessage"] = "You cannot delete your own account.";
                return RedirectToAction("Users");
            }

            // جلب المستخدم من Identity بناءً على البريد الإلكتروني
            var user = await _userManger.FindByEmailAsync(email);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction("Users");
            }

            // حذف البيانات من جدول RegisterValidation
            var userReg = _context.TbRegester.FirstOrDefault(u => u.Email == email);
            if (userReg != null)
            {
                _context.TbRegester.Remove(userReg);
                await _context.SaveChangesAsync();
            }

            // حذف الرسائل من جدول TbMessages
            var userMessages = _context.TbMessages.Where(m => m.Email == email).ToList();
            if (userMessages.Any())
            {
                _context.TbMessages.RemoveRange(userMessages);
                await _context.SaveChangesAsync();
            }

            // حذف المستخدم من Identity
            var result = await _userManger.DeleteAsync(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "User deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete user.";
            }

            return RedirectToAction("Users");
        }



        public IActionResult AddNewUser()
        {
            return View();
        }



        [HttpGet]
        public async Task<IActionResult> ProductList()
        {
            // جلب المستخدم الحالي
            var user = await _userManger.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("LoginPage"); // إذا لم يتم العثور على المستخدم
            }

            // إنشاء نموذج AdminTemplate
            var adminTemplate = new AdminTemplate
            {
                // جلب قائمة المنتجات من جدول TbMenus
                MenuLists = await _context.TbMenus.ToListAsync(),
                // يمكنك إضافة أي خصائص أخرى مثل بيانات المستخدم هنا
                User = await _context.TbRegester.FirstOrDefaultAsync(u => u.Email == user.Email)
            };

            // إرسال البيانات إلى الـ View
            return View(adminTemplate);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteItem(int id)
        {
            // إنشاء نموذج AdminTemplate
            var adminTemplate = new AdminTemplate
            {
                // جلب قائمة المنتجات من جدول TbMenus
                MenuLists = await _context.TbMenus.ToListAsync(),
            };

            // البحث عن العنصر بناءً على الـ id من قائمة MenuLists
            var menuItem = adminTemplate.MenuLists.FirstOrDefault(m => m.ItemsId == id);
            if (menuItem == null)
            {
                return NotFound(); // إذا لم يتم العثور على العنصر
            }

            // حذف العنصر
            _context.TbMenus.Remove(menuItem);
            await _context.SaveChangesAsync(); // حفظ التغييرات في قاعدة البيانات

            // إعادة التوجيه إلى صفحة القائمة
            return RedirectToAction("ProductList");
        }



  
        [HttpGet]
        public async Task<IActionResult> EditProduct(int id)
        {

            AdminTemplate admin = new AdminTemplate();
            admin.Product = oClsItems.GetById(id);

            return View(admin); 
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(int id, AdminTemplate model, IFormFile ItemImageFile)
        {

            var product = await _context.TbMenus.FindAsync(id);
            if (product == null)
            {
                return NotFound(); // إذا لم يتم العثور على المنتج
            }

            // تحديث الحقول النصية
            product.ItemName = model.Product.ItemName;
            product.TypeName = model.Product.TypeName;
            product.Price = model.Product.Price;
            product.SalePrice = model.Product.SalePrice;
            product.Sale = model.Product.Sale;

            // معالجة رفع الصورة
            if (ItemImageFile != null && ItemImageFile.Length > 0)
            {
                // تحديد مسار حفظ الصورة
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/UploadsImage/ItemImage");
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ItemImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                // رفع الصورة إلى المسار المحدد
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ItemImageFile.CopyToAsync(stream);
                }

                // تحديث اسم الصورة في قاعدة البيانات
                product.ItemImage = fileName;
            }
            else
            {
                // الاحتفاظ بالصورة الحالية إذا لم يتم رفع صورة جديدة
                product.ItemImage = model.Product.ItemImage ?? "default.jpg"; // استخدام صورة افتراضية إذا كانت الصورة الحالية فارغة
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Message"] = "Product updated successfully!";
                return RedirectToAction("ProductList");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
                return View(model);
            }
        }


        public async Task<IActionResult> Sales()
        {
            // جلب المستخدم الحالي
            var user = await _userManger.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("LoginPage"); // لو المستخدم مش موجود
            }

            // جلب بيانات المستخدم من جدول TbRegister
            var userRegister = _context.TbRegester.FirstOrDefault(u => u.Email == user.Email);

            if (userRegister == null)
            {
                return NotFound(); // لو بيانات المستخدم مش موجودة في TbRegister
            }

            // جلب قائمة الطلبات مع بيانات المستخدم (Country, City, Address)
            var ordersWithUserData = (from order in _context.TbOrders
                                      join reg in _context.TbRegester
                                      on order.UserEmail equals reg.Email
                                      select new Orders
                                      {
                                          OrderId = order.OrderId,
                                          UserName = order.UserName,
                                          UserEmail = order.UserEmail,
                                          Country = reg.Country, // إضافة بيانات Country
                                          City = reg.City,       // إضافة بيانات City
                                          Address = reg.Address, // إضافة بيانات Address
                                          OrderDate = order.OrderDate,
                                          DeliveryDate = order.DeliveryDate,
                                          TotalAmount = order.TotalAmount
                                      }).ToList();

            // إنشاء نموذج AdminTemplate
            var adminTemplate = new AdminTemplate
            {
                // تعيين قائمة الطلبات
                lstOrders = ordersWithUserData,

                // إعداد طلب افتراضي (يمكن تعديله حسب الحاجة)
                Order = new Orders(),

                // جلب بيانات المستخدم الحالي
                User = userRegister, // تمرير بيانات المستخدم من TbRegister

                // جلب قائمة الرسائل
                lstAdmin = _context.TbMessages.ToList(),

                // جلب بيانات الرسالة للمستخدم الحالي
                Admin = _context.TbMessages.FirstOrDefault(u => u.Email == user.Email),

                // جلب قائمة المنتجات
                MenuLists = _context.TbMenus.ToList(),

                // إعداد منتج افتراضي
                Product = new MenuList()
            };

            if (adminTemplate.User == null)
            {
                return NotFound(); // لو البيانات مش موجودة
            }

            return View(adminTemplate);
        }




        // GET: AddProduct
        [HttpGet]
        public IActionResult AddProduct()
        {
            // جلب المستخدم الحالي
            var user = _userManger.GetUserAsync(User).Result;
            if (user == null)
            {
                return RedirectToAction("LoginPage"); // إذا لم يتم العثور على المستخدم
            }

            // إنشاء نموذج AdminTemplate
            var model = new AdminTemplate
            {
                // إضافة نموذج فارغ للمنتج
                Product = new MenuList(),
                // جلب بيانات المستخدم من جدول TbRegester
                User = _context.TbRegester.FirstOrDefault(u => u.Email == user.Email)
            };

            return View(model); // تمرير AdminTemplate إلى الـ View
        }


        // POST: AddProduct
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(AdminTemplate model, IFormFile ItemImageFile)
        {
            

            // معالجة رفع الصورة
            string fileName = "default.jpg";
            if (ItemImageFile != null && ItemImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/UploadsImage/ItemImage");
                fileName = Guid.NewGuid().ToString() + Path.GetExtension(ItemImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ItemImageFile.CopyToAsync(stream);
                }
            }

            // إنشاء المنتج الجديد
            var newProduct = new MenuList
            {
                ItemName = model.Product.ItemName,
                TypeName = model.Product.TypeName,
                Price = model.Product.Price,
                SalePrice = model.Product.SalePrice,
                Sale = model.Product.Sale,
                ItemImage = fileName,
                
            };

            _context.TbMenus.Add(newProduct);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Product added successfully!";
            return RedirectToAction("ProductList");
        }






        public async Task<IActionResult> Reports()
        {
            // جلب المستخدم الحالي
            var user = await _userManger.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("LoginPage"); // إعادة التوجيه إذا لم يتم العثور على المستخدم
            }

            // جلب قائمة الرسائل من جدول TbMessages
            var messages = await _context.TbMessages.ToListAsync();

            // جلب بيانات المستخدم الحالي من جدول TbRegester
            var currentUser = await _context.TbRegester.FirstOrDefaultAsync(u => u.Email == user.Email);

            // التحقق إذا كانت البيانات غير موجودة
            if (currentUser == null || messages == null)
            {
                return NotFound(); // إذا كانت البيانات غير موجودة
            }

            // تمرير البريد الإلكتروني للمستخدم الحالي
            ViewBag.CurrentUserEmail = user.Email;

            // عرض الصفحة مع الرسائل وبيانات المستخدم
            return View(messages); // تمرير قائمة الرسائل بدلاً من AdminTemplate
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAllMessages(int id)
        {
            // جلب المستخدم الحالي
            var user = await _userManger.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("LoginPage"); // إعادة التوجيه إذا لم يتم العثور على المستخدم
            }

            // جلب الرسالة من جدول TbMessages باستخدام الـ Id
            var message = await _context.TbMessages.FindAsync(id);
            if (message == null)
            {
                return NotFound(); // إذا لم يتم العثور على الرسالة
            }

            // التأكد من أن الرسالة تخص المستخدم الحالي
            if (message.Email != user.Email)
            {
                // حذف الرسالة
                _context.TbMessages.Remove(message);// إذا كانت الرسالة لا تخص المستخدم الحالي، لا يمكنه حذفها
            }
            else
            {
                _context.TbMessages.Remove(message);
            }

            // حذف الرسالة
          
            await _context.SaveChangesAsync(); // حفظ التغييرات في قاعدة البيانات

            return RedirectToAction("Reports"); // إعادة التوجيه إلى صفحة عرض الرسائل بعد الحذف
        }

        public async Task<IActionResult> FeedBack()
        {
            // جلب المستخدم الحالي
            var user = await _userManger.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("LoginPage"); // إعادة التوجيه إذا لم يتم العثور على المستخدم
            }

            // جلب بيانات المستخدم من جدول TbRegester بناءً على البريد الإلكتروني
            var customData = _context.TbRegester.FirstOrDefault(u => u.Email == user.Email);
            if (customData == null)
            {
                return NotFound(); // إذا لم يتم العثور على البيانات
            }

            // تمرير البيانات إلى الـ View
            var model = new MessagesTable
            {
                UserName = customData.UserName,
                Email = customData.Email
            };

            return View(model); // عرض البيانات في النموذج
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FeedBack(RegisterValidation model)
        {
            // جلب المستخدم الحالي
            var user = await _userManger.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("LoginPage"); // إعادة التوجيه إذا لم يتم العثور على المستخدم
            }

            // جلب بيانات المستخدم بناءً على الـ Email من جدول TbRegester
            var customData = _context.TbRegester.FirstOrDefault(u => u.Email == user.Email);
            if (customData == null)
            {
                ModelState.AddModelError(string.Empty, "User data not found.");
                return View(model); // إرجاع النموذج إذا لم يتم العثور على البيانات
            }

            // إنشاء سجل جديد في جدول TbMessages
            var newMessage = new MessagesTable
            {
                UserName = customData.UserName, // اسم المستخدم
                Email = customData.Email,      // البريد الإلكتروني
                Message = model.Message,
                ProfileImg = customData.ProfilePicture, // استخدام صورة الملف الشخصي من جدول TbRegester
                CreatedAt = DateTime.Now // وقت الإنشاء
            };

            try
            {
                // إضافة الرسالة الجديدة إلى جدول TbMessages
                await _context.TbMessages.AddAsync(newMessage);
                await _context.SaveChangesAsync(); // حفظ التغييرات في قاعدة البيانات

                return RedirectToAction("Reports"); // إعادة التوجيه إلى صفحة عرض الرسائل
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
                return View(model); // إرجاع النموذج في حالة حدوث خطأ
            }
        }



        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> UploadMenuPicture(int id, IFormFile newImage)
        //{
        //    if (newImage != null && newImage.Length > 0)
        //    {
        //        // تحديد مسار حفظ الصورة
        //        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/UploadsImage/ItemImage", newImage.FileName);

        //        using (var stream = new FileStream(filePath, FileMode.Create))
        //        {
        //            await newImage.CopyToAsync(stream);
        //        }

        //        // تحديث اسم الصورة في قاعدة البيانات
        //        var menuItem = await _context.TbMenus.FindAsync(id);
        //        if (menuItem != null)
        //        {
        //            menuItem.ItemImage = newImage.FileName;
        //            await _context.SaveChangesAsync();
        //            TempData["Message"] = "Image uploaded successfully!";
        //        }
        //        else
        //        {
        //            TempData["Error"] = "Menu item not found.";
        //        }
        //    }
        //    else
        //    {
        //        TempData["Error"] = "Please select a valid image file.";
        //    }

        //    return RedirectToAction("EditProduct", new { id });
        //}






        //[HttpPost]
        //public async Task<IActionResult> UploadMenuPicture(int userId, IFormFile ProfilePicture)
        //{
        //    if (ProfilePicture != null && ProfilePicture.Length > 0)
        //    {
        //        // تحديد مسار حفظ الصورة
        //        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/UploadsImage/ItemImage", ProfilePicture.FileName);

        //        using (var stream = new FileStream(filePath, FileMode.Create))
        //        {
        //            await ProfilePicture.CopyToAsync(stream);
        //        }

        //        // حفظ اسم الصورة في قاعدة البيانات باستخدام userId

        //        var user = _context.TbMenus.FirstOrDefault(u => u.ItemsId == userId); // استبدل Id بالحقل المستخدم لتحديد المستخدم
        //        if (user != null)
        //        {
        //            user.ItemImage = ProfilePicture.FileName;
        //            await _context.SaveChangesAsync();
        //            TempData["Message"] = "Profile picture uploaded successfully!";
        //        }
        //        else
        //        {
        //            TempData["Error"] = "User not found.";
        //        }
        //    }
        //    else
        //    {
        //        TempData["Error"] = "Please select a valid image file.";
        //    }

        //    return RedirectToAction("EditProduct", new { id = userId });
        //}









    }
}
