using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ResturantProject.Bl;
using ResturantProject.Models;
using System.IO;

namespace ResturantProject.Controllers
{
    public class FeatureController : Controller
    {
        ICustomer oClsCustomer;
        UserManager<IdentityUser> _userManger;
        SignInManager<IdentityUser> _signInManager;
        private readonly ConfigContext _context;

        public FeatureController(ICustomer Customer,
            UserManager<IdentityUser> userManger,
            SignInManager<IdentityUser> signInManager,
            ConfigContext context)
        {
            _userManger = userManger;
            _signInManager = signInManager;
            _context = context;
            oClsCustomer = Customer;
        }

        public async Task<IActionResult> Profile()
        {
            var user = await _userManger.GetUserAsync(User); // جلب المستخدم الحالي
            if (user == null)
            {
                return RedirectToAction("LoginPage"); // لو المستخدم مش موجود
            }

            var customData = _context.TbRegester.FirstOrDefault(u => u.Email == user.Email); // جلب البيانات الإضافية
            if (customData == null)
            {
                return NotFound(); // لو البيانات مش موجودة
            }

            return View(customData); // عرض البيانات في الفورم
        }

        // GET: EditPrivacySettings
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            // جلب بيانات المستخدم بناءً على الـ RegisterId من جدول TbRegester
            var customData = _context.TbRegester.FirstOrDefault(u => u.RegisterId == id);
            if (customData == null)
            {
                return NotFound(); // إذا لم يتم العثور على البيانات
            }

            // جلب بيانات المستخدم من جدول Identity
            var user = await _userManger.FindByEmailAsync(customData.Email);
            if (user == null)
            {
                return NotFound(); // إذا لم يتم العثور على المستخدم في جدول Identity
            }

            // تمرير البيانات إلى الـ View
            var model = new RegisterValidation
            {
                UserName = customData.UserName,
                Phone = customData.Phone,
                Country = customData.Country,
                Gender = customData.Gender,
                Email = customData.Email,
                Address = customData.Address,
                City = customData.City,
                
                // تأكد من تضمين الـ Email
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RegisterValidation model)
        {
            // جلب بيانات المستخدم بناءً على الـ Email من جدول Identity
            var user = await _userManger.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("LoginPage"); // إذا لم يتم العثور على المستخدم
            }

            // جلب بيانات المستخدم بناءً على الـ Email من جدول TbRegester
            var customData = _context.TbRegester.FirstOrDefault(u => u.Email == user.Email);
            if (customData == null)
            {
                ModelState.AddModelError(string.Empty, "User data not found.");
                return View(model); // إذا لم يتم العثور على البيانات
            }

            // تحديث البيانات في جدول TbRegester
            customData.UserName = model.UserName;
            customData.Phone = model.Phone;
            customData.Country = model.Country;
            customData.Gender = model.Gender;
            customData.Address = model.Address;
            customData.City = model.City;

            // تحديث البيانات في جدول Identity
            user.UserName = model.UserName;
            user.PhoneNumber = model.Phone;

            try
            {
                // تحديث البيانات في جدول Identity
                var identityResult = await _userManger.UpdateAsync(user);
                if (!identityResult.Succeeded)
                {
                    foreach (var error in identityResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View(model); // إذا حدث خطأ أثناء تحديث بيانات Identity
                }

                // تحديث البيانات في جدول TbRegester
                _context.TbRegester.Update(customData);

                // تحديث البيانات في جدول Orders
                var orders = _context.TbOrders.Where(o => o.UserEmail == user.Email).ToList();
                foreach (var order in orders)
                {
                    order.Country = model.Country;
                    order.City = model.City;
                    order.Address = model.Address;
                    _context.TbOrders.Update(order); // تحديث كل طلب بالبيانات الجديدة
                }

                // حفظ جميع التغييرات
                await _context.SaveChangesAsync();

                return RedirectToAction("Profile"); // إعادة التوجيه إلى صفحة الملف الشخصي بعد الحفظ بنجاح
            }
            catch (Exception ex)
            {
                // في حالة حدوث استثناء أثناء الحفظ
                ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
                return View(model); // إرجاع الفورم في حالة حدوث خطأ
            }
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

                return RedirectToAction("ReviewPage"); // إعادة التوجيه إلى صفحة عرض الرسائل
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
                return View(model); // إرجاع النموذج في حالة حدوث خطأ
            }
        }


        public async Task<IActionResult> ReviewPage()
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
        public async Task<IActionResult> DeleteMessage(int id)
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
                return Forbid(); // إذا كانت الرسالة لا تخص المستخدم الحالي، لا يمكنه حذفها
            }

            // حذف الرسالة
            _context.TbMessages.Remove(message);
            await _context.SaveChangesAsync(); // حفظ التغييرات في قاعدة البيانات

            return RedirectToAction("ReviewPage"); // إعادة التوجيه إلى صفحة عرض الرسائل بعد الحذف
        }


        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteMessage(int id)
        //{
        //    // جلب الرسالة من جدول TbMessages باستخدام الـ Id
        //    var message = await _context.TbMessages.FindAsync(id);
        //    if (message == null)
        //    {
        //        return NotFound(); // إذا لم يتم العثور على الرسالة
        //    }

        //    // حذف الرسالة
        //    _context.TbMessages.Remove(message);
        //    await _context.SaveChangesAsync(); // حفظ التغييرات في قاعدة البيانات

        //    return RedirectToAction("ReviewPage"); // إعادة التوجيه إلى صفحة عرض الرسائل بعد الحذف
        //}




        // تحميل صورة الملف الشخصي



        [HttpPost]
        public async Task<IActionResult> UploadProfilePicture(IFormFile ProfilePicture)
        {
            if (ProfilePicture != null && ProfilePicture.Length > 0)
            {
                // تحديد مسار حفظ الصورة
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/UploadsImage/ItemImage", ProfilePicture.FileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ProfilePicture.CopyToAsync(stream);
                }

                // حفظ اسم الصورة في قاعدة البيانات (مثلاً)
                var userId = User.Identity.Name; // افترض أنك تستخدم Identity
                var user = _context.TbRegester.FirstOrDefault(u => u.UserName == userId);
                if (user != null)
                {
                    user.ProfilePicture = ProfilePicture.FileName;
                    _context.SaveChanges();
                }

                TempData["Message"] = "Profile picture uploaded successfully!";
            }
            else
            {
                TempData["Error"] = "Please select a valid image file.";
            }

            return RedirectToAction("Profile");
        }




        //============================================================== My Orders ================================================================

        [Authorize]
        public async Task<IActionResult> MyOrders()
        {
            // الحصول على المستخدم الحالي
            var user = await _userManger.GetUserAsync(User);
            if (user == null)
            {
                TempData["ErrorMessage"] = "You need to log in to view your orders.";
                return RedirectToAction("Login", "Account");
            }

            // جلب التفاصيل الخاصة بالطلبات للمستخدم من قاعدة البيانات
            var orderDetails = await _context.TbOrderDetails
                .Include(od => od.Order) // جلب الطلبات المرتبطة
                .Where(od => od.Order.UserId == user.Id) // التأكد أن الطلبات تخص المستخدم
                .ToListAsync();

            // إذا لم يكن هناك تفاصيل للطلبات
            if (!orderDetails.Any())
            {
                TempData["InfoMessage"] = "You have no orders yet.";
                return View(new List<OrderDetails>());
            }

            // عرض التفاصيل في الصفحة
            return View(orderDetails);
        }


        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                // تحقق من تطابق كلمة المرور الجديدة مع تأكيد كلمة المرور
                if (model.NewPassword != model.ConfirmPassword)
                {
                    ModelState.AddModelError("ConfirmPassword", "New Password and Confirm Password must match.");
                    return View(model); // إذا لم تتطابق، ارجع للـ View مع الرسالة
                }

                // تحقق من كلمة المرور القديمة
                var user = await _userManger.GetUserAsync(User);
                var result = await _userManger.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);

                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "Your password has been changed successfully!";
                    // إذا تم تغيير كلمة المرور بنجاح
                    return RedirectToAction("ChangePassword");
                }

                // إذا حدث خطأ في تغيير كلمة المرور
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // إذا كانت هناك مشاكل في البيانات أو في التحقق من كلمة المرور
            return View(model);
        }






    }
}



