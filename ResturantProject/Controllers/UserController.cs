using Microsoft.AspNetCore.Mvc;
using ResturantProject.Bl;
using ResturantProject.Models;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Net.Mail;
using System.Net;



namespace ResturantProject.Controllers
{
    public class UserController : Controller
    {

        IMenus oClsItems;
        ICustomer oClsUser;
        UserManager<IdentityUser> _userManger;
        SignInManager<IdentityUser> _signInManager;
        private readonly ConfigContext _context;

        public UserController(IMenus Items,
            UserManager<IdentityUser> userManger,
            SignInManager<IdentityUser> signInManager,
            ConfigContext context)
        {
            oClsItems = Items;
            _userManger = userManger;
            _signInManager = signInManager;
            _context = context;
        }

        public IActionResult LandingPage(string scrollTo, int itemId)
        {
            VwHomePage vm = new VwHomePage();
            // الحصول على جميع العناصر من قاعدة البيانات
            vm.lstAllItems = oClsItems.GetAllItemsData(null).Take(15).ToList();
            vm.lstMenuItems = oClsItems.GetAll(null).Take(15).ToList();
            vm.lstRice = oClsItems.GetItemsByType("Side").ToList();
            vm.lstPizza = oClsItems.GetItemsByType("Pizza").ToList();
            vm.lstChicken = oClsItems.GetItemsByType("Main Dishes").ToList();
            vm.lstBurgers = oClsItems.GetItemsByType("Burgers").ToList();
            vm.lstApitizars = oClsItems.GetItemsByType("Appetizers").ToList();
            vm.lstSalads = oClsItems.GetItemsByType("Salads").ToList();
            vm.lstDesrets = oClsItems.GetItemsByType("Desserts").ToList();
            vm.lstSoups = oClsItems.GetItemsByType("Soups").ToList();
            vm.lstFreeItems = oClsItems.GetAllItemsData(null).Take(3).ToList();
            vm.lstNewItems = oClsItems.GetAllItemsData(null).Take(10).ToList();
            ViewBag.ScrollTo = scrollTo;
            return View(vm);
        }

        // =============================== Using GetAllItemsData() Method from ClsMenuItems ================================
        public IActionResult HomePage(string scrollTo,int itemId)
        {
            VwHomePage vm = new VwHomePage();
            // الحصول على جميع العناصر من قاعدة البيانات
            vm.lstAllItems = oClsItems.GetAllItemsData(null).Take(15).ToList();
            vm.lstMenuItems=oClsItems.GetAll(null).Take(15).ToList();
            vm.lstRice = oClsItems.GetItemsByType("Side").ToList();
            vm.lstPizza=oClsItems.GetItemsByType("Pizza").ToList();
            vm.lstChicken=oClsItems.GetItemsByType("Main Dishes").ToList();
            vm.lstBurgers=oClsItems.GetItemsByType("Burgers").ToList();
            vm.lstApitizars = oClsItems.GetItemsByType("Appetizers").ToList();
            vm.lstSalads=oClsItems.GetItemsByType("Salads").ToList();
            vm.lstDesrets = oClsItems.GetItemsByType("Desserts").ToList();
            vm.lstSoups = oClsItems.GetItemsByType("Soups").ToList();
            vm.lstFreeItems=oClsItems.GetAllItemsData(null).Take(3).ToList();
            vm.lstNewItems= oClsItems.GetAllItemsData(null).Take(10).ToList();
            ViewBag.ScrollTo = scrollTo;
            return View(vm);
        }


        // ================================= Using GetById() Method from ClsMenuItems =====================================================
        public IActionResult AddCart(int? Id)
        {
            var item = new MenuList();

            // إذا تم تمرير معرف (Id) معين، قم بجلب العنصر المقابل
            if (Id != null)
            {
                item = oClsItems.GetById(Convert.ToInt32(Id));
            }
            else
            {
                // إذا لم يتم تمرير Id، اختر عنصر عشوائي من القائمة
                var items = oClsItems.GetAll(null).ToList();
                Random rand = new Random();
                item = items[rand.Next(items.Count)]; // اختيار عنصر عشوائي من القائمة
            }

            return View(item);
        }


        // ============================= Using Save() Method from ClsMenuItems ====================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(MenuList category)
        {
            if (!ModelState.IsValid)
            {
                return View("AddCart", category);
            }

            oClsItems.Save(category);
            return RedirectToAction("Cart");
        }

        // =================================== Using Delete() Method from ClsMenuItems ============================================


        //===================================== Register Page =====================================================
        public IActionResult RegisterPage()
        {
           
            return View(new RegisterValidation());
        }

        [HttpPost]
        public async Task<IActionResult> RegisterPage(RegisterValidation model)
        {
            // التحقق من صحة النموذج أولاً
            if (!ModelState.IsValid)
            {
                return View(model); // إذا كانت البيانات غير صحيحة
            }

            // التحقق من أن البريد الإلكتروني يحتوي على @gmail.com
            if (!model.IsEmailValid())
            {
                ModelState.AddModelError("Email", "Email must be in the format: example@gmail.com.");
                return View(model); // إذا كان البريد الإلكتروني غير صحيح
            }

            // التحقق يدويًا من تطابق كلمة المرور وتأكيدها
            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Please Enter The Same Password.");
                return View(model);
            }

            // التحقق إذا كان البريد الإلكتروني موجودًا مسبقًا
            var existingUser = await _userManger.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError(string.Empty, "Email is already registered.");
                return View(model); // إذا كان البريد الإلكتروني مسجلًا مسبقًا
            }

            // إنشاء مستخدم جديد في جدول Identity
            var user = new IdentityUser
            {
                UserName = model.UserName,
                Email = model.Email,
                PhoneNumber = model.Phone,
            };

            try
            {
                // إنشاء المستخدم في جدول Identity
                var result = await _userManger.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    // حفظ البيانات في جدول TbRegester
                    var newRegister = new RegisterValidation
                    {
                        UserName = model.UserName,
                        Email = model.Email,
                        Phone = model.Phone,
                        ConfirmPassword = model.ConfirmPassword,
                        Password = model.Password // كلمة المرور مشفرة تلقائيًا في Identity
                    };

                    _context.TbRegester.Add(newRegister);
                    await _context.SaveChangesAsync(); // حفظ التغييرات في قاعدة البيانات

                    // تسجيل الدخول بعد إنشاء المستخدم
                    await _signInManager.SignInAsync(user, isPersistent: false);

                   
                        return RedirectToAction("Done");
                   
                }

                // إذا حدث خطأ أثناء إنشاء المستخدم
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            catch (Exception ex)
            {
                // في حالة حدوث استثناء أثناء العملية
                ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
            }

            return View(model); // إرجاع الفورم في حالة حدوث خطأ
        }










        //========================================== Login Page ================================================
        public IActionResult LoginPage(string returnUrl)
        {
            LoginValidation model = new LoginValidation()
            {
                ReturnUrl = returnUrl,
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> LoginPage(LoginValidation model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); // إذا كانت البيانات غير صحيحة
            }

            // البحث عن المستخدم باستخدام البريد الإلكتروني
            var user = await _userManger.FindByEmailAsync(model.Email);
            if (user == null)
            {
                // إضافة رسالة خطأ في حالة عدم العثور على المستخدم
                ModelState.AddModelError("Email", "Invalid Email or Password");
                return View(model); // إرجاع النموذج مع رسالة الخطأ
            }

            try
            {
                var loginResult = await _signInManager.PasswordSignInAsync(user, model.Password, isPersistent: true, lockoutOnFailure: false);

                if (loginResult.Succeeded)
                {
                    // إعادة التوجيه للصفحة المناسبة بعد تسجيل الدخول
                    if (string.IsNullOrEmpty(model.ReturnUrl))
                    {
                        return RedirectToAction("HomePage");
                    }
                    else
                    {
                        return Redirect(model.ReturnUrl);
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again later.");
            }

            // إذا فشل تسجيل الدخول (بسبب كلمة مرور غير صحيحة أو مشكلة أخرى)
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model); // إرجاع النموذج مع رسالة الخطأ
        }






        //=========================================== Logout ===============================================
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("LandingPage");
        }


        //=========================================== Delete Account ===============================================

        

            // Delete Account Method
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> DeleteAccount()
            {
                var user = await _userManger.GetUserAsync(User);
                if (user != null)
                {
                    // حذف البيانات من جدول TbRegester (أو الجداول المرتبطة)
                    var userReg = _context.TbRegester.FirstOrDefault(u => u.Email == user.Email);
                    if (userReg != null)
                    {
                        _context.TbRegester.Remove(userReg);
                        await _context.SaveChangesAsync();
                    }

                    // حذف الحساب من Identity
                    var result = await _userManger.DeleteAsync(user);
                    if (result.Succeeded)
                    {
                        // تسجيل الخروج بعد الحذف
                        await _signInManager.SignOutAsync();

                        // إعادة توجيه إلى صفحة تسجيل الدخول بعد الحذف
                        return RedirectToAction("LoginPage", "User");
                    }
                    else
                    {
                        // في حالة حدوث خطأ
                        ModelState.AddModelError(string.Empty, "Failed to delete account.");
                    }
                }

                return View();
            }




  






     

        public ActionResult Done() 
        {
            return View();
        }






            //[HttpGet]
            //public ActionResult ContactUs()
            //{
            //    return View();
            //}

            //[HttpPost]
            //public ActionResult ContactUs(ContactFormModel model)
            //{
               
            //        try
            //        {
            //            // إعدادات البريد الإلكتروني
            //            var fromAddress = new MailAddress("sender-email@example.com", "Sender Name"); // أي بريد إلكتروني تريد أن يرسل الرسالة
            //            var toAddress = new MailAddress("elcamino020@gmail.com"); // البريد الذي سيستقبل الرسالة

            //            // إذا كنت تستخدم التحقق بخطوتين في Gmail، استخدم كلمة مرور التطبيقات هنا
            //            const string fromPassword = "your-app-password"; // كلمة مرور التطبيقات إذا كنت تستخدم التحقق بخطوتين

            //            var smtp = new SmtpClient
            //            {
            //                Host = "smtp.gmail.com", // أو مزود البريد الإلكتروني الخاص بك
            //                Port = 587,
            //                EnableSsl = true,
            //                DeliveryMethod = SmtpDeliveryMethod.Network,
            //                UseDefaultCredentials = false,
            //                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            //            };

            //            // إرسال البريد الإلكتروني
            //            using (var message = new MailMessage(fromAddress, toAddress)
            //            {
            //                Subject = model.Subject,
            //                Body = $"Name: {model.Name}\nEmail: {model.Email}\n\nMessage:\n{model.Message}"
            //            })
            //            {
            //                smtp.Send(message);
            //            }

            //            // إظهار رسالة نجاح
            //            TempData["SuccessMessage"] = "Your message has been sent successfully!";
            //            return RedirectToAction("ContactUs");
            //        }
            //        catch (Exception ex)
            //        {
            //            // إظهار رسالة خطأ في حال حدوث مشكلة
            //            ModelState.AddModelError("", $"An error occurred: {ex.Message}");
            //        }
               

            //    return View(model);
            //}
      

}

    }

























