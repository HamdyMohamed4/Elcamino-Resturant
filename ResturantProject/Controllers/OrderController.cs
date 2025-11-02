using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ResturantProject.Bl;
using ResturantProject.Models;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ResturantProject.Controllers
{
    public class OrderController : Controller
    {
        private readonly IMenus _itemService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ConfigContext _context;

        public OrderController(
            IMenus itemService,
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            ConfigContext context)
        {
            _itemService = itemService;
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        // Display Order Page
        public IActionResult Order()
        {
            var items = _itemService.GetData().ToList();
            var randomItems = items.OrderBy(x => Guid.NewGuid()).Take(24).ToList();
            return View(randomItems);
        }

        // Display Cart Page

        [Authorize]
        public IActionResult Cart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = "You need to log in to view your cart.";
                return RedirectToAction("Login", "Account");
            }

            var cart = GetCartFromSession(userId);
            return View(cart);
        }

        // Add Item to Cart
        [Authorize]
        public IActionResult AddToCart(int itemId, int quantity = 1)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login"); // تأكد إن المستخدم مسجّل دخول
            }

            var cart = GetCartFromSession(userId) ?? new VwHomePage();
            cart.lstMenuItems ??= new List<MenuList>();

            var item = _itemService.GetById(itemId);

            if (item != null)
            {
                var itemInList = cart.lstMenuItems.FirstOrDefault(a => a.ItemsId == itemId);
                if (itemInList != null)
                {
                    itemInList.Qty += quantity;
                    itemInList.Total = itemInList.Qty * itemInList.Price;
                }
                else
                {
                    cart.lstMenuItems.Add(new MenuList
                    {
                        ItemsId = item.ItemsId,
                        TypeName = item.TypeName,
                        ItemName = item.ItemName,
                        Price = item.SalePrice,
                        Qty = quantity,
                        Total = item.SalePrice * quantity
                    });
                }

                cart.TotalPrice = cart.lstMenuItems.Sum(a => a.Total);
                SaveCartToSession(userId, cart);
            }

            return RedirectToAction("Cart");
        }

        [HttpPost]
        [Route("Order/Delete")]
        public IActionResult Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User not logged in");
            }

            var cart = GetCartFromSession(userId);
            if (cart == null || cart.lstMenuItems == null)
            {
                TempData["ErrorMessage"] = "Cart is empty.";
                return RedirectToAction("Cart");
            }

            var item = cart.lstMenuItems.FirstOrDefault(a => a.ItemsId == id);
            if (item != null)
            {
                cart.lstMenuItems.Remove(item);
                cart.TotalPrice = cart.lstMenuItems.Sum(a => a.Total);
                SaveCartToSession(userId, cart);
                TempData["SuccessMessage"] = "Item removed from cart.";
            }
            else
            {
                TempData["ErrorMessage"] = "Item not found in the cart.";
            }

            return RedirectToAction("Cart");
        }



        [HttpPost]
        public async Task<IActionResult> CheckOut()
        {
            // الحصول على الـ userId لتحديد سلة المستخدم
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = "You need to log in to complete the checkout.";
                return RedirectToAction("Login", "Account");
            }

            // الحصول على بيانات العربة من الـ Session
            var cart = GetCartFromSession(userId);
            if (cart == null || !cart.lstMenuItems.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction("Cart");
            }

            // الحصول على بيانات المستخدم
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found. Please log in.";
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // إنشاء طلب جديد
                var order = new Orders
                {
                    UserId = user.Id,
                    UserEmail = user.Email,
                    UserName = user.UserName,
                    OrderName = $"Order by {user.UserName}",
                    OrderDate = DateTime.Now,
                    DeliveryDate = DateTime.Now.AddHours(1),
                    TotalAmount = cart.TotalPrice
                };

                _context.TbOrders.Add(order);
                await _context.SaveChangesAsync();

                // إضافة تفاصيل الطلب
                foreach (var item in cart.lstMenuItems)
                {
                    var orderDetail = new OrderDetails
                    {
                        OrderId = order.OrderId,
                        MenuListId = item.ItemsId,
                        Quantity = item.Qty,
                        Price = item.Price,
                        Total = item.Price * item.Qty,
                        OrderDate = order.OrderDate,
                        ItemName = item.ItemName ?? "Unknown Item",
                        ItemImage = item.ItemImage ?? "Unknown Image",
                        TypeName = item.TypeName
                    };

                    _context.TbOrderDetails.Add(orderDetail);
                }

                await _context.SaveChangesAsync();

                // حذف بيانات العربة من الـ Session
                HttpContext.Session.Remove($"Cart_{userId}");

                // تمرير بيانات الطلب إلى الـ View
                cart.lstOrders = await _context.TbOrderDetails
                    .Where(od => od.OrderId == order.OrderId)
                    .ToListAsync();
                cart.objOrder = order;

                TempData["SuccessMessage"] = "Order placed successfully!";
                return View("OrderSuccessful", cart);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while processing your order. Please try again.";
                return RedirectToAction("Cart");
            }
        }



        [HttpPost]
        public IActionResult UpdateCartQuantity([FromBody] CartUpdateModel model)
        {
            if (model == null || model.ProductId <= 0 || model.Quantity <= 0)
            {
                return BadRequest("Invalid request data");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User not logged in");
            }

            var cart = GetCartFromSession(userId);
            if (cart == null || cart.lstMenuItems == null)
            {
                return BadRequest("Cart is empty");
            }

            var product = cart.lstMenuItems.FirstOrDefault(p => p.ItemsId == model.ProductId);
            if (product != null)
            {
                product.Qty = model.Quantity;
                product.Total = product.Price * product.Qty;
            }

            // تحديث الإجمالي
            cart.TotalPrice = cart.lstMenuItems.Sum(p => p.Total);

            // حفظ البيانات الجديدة في الـ Session
            SaveCartToSession(userId, cart);

            return Ok(new { success = true, totalPrice = cart.TotalPrice });
        }



        // **موديل البيانات المستقبلة**
        public class CartUpdateModel
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }
        }

        [Authorize] // إضافة التحقق من تسجيل الدخول
        [HttpPost]
        public async Task<IActionResult> BuyNow(int productId, int quantity, string returnUrl)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = "You need to log in to complete the purchase.";
                return RedirectToAction("LoginPage", "User", new { returnUrl = Url.Action("Cart", "Order", new { productId, quantity }) });
            }

            try
            {
                // جلب بيانات المستخدم
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    TempData["ErrorMessage"] = "User not found. Please log in.";
                    return RedirectToAction("LoginPage", "User");
                }

                // جلب المنتج من جدول TbMenus
                var product = await _context.TbMenus.FindAsync(productId);
                if (product == null)
                {
                    TempData["ErrorMessage"] = "The product does not exist.";
                    return RedirectToAction("HomePage", "User");
                }

                // إنشاء الطلب الرئيسي
                var order = new Orders
                {
                    UserId = user.Id,
                    UserEmail = user.Email,
                    UserName = user.UserName,
                    OrderName = $"Order by {user.UserName}",
                    OrderDate = DateTime.Now,
                    DeliveryDate = DateTime.Now.AddDays(3),
                    TotalAmount = product.Price * quantity
                };

                _context.TbOrders.Add(order);
                await _context.SaveChangesAsync();

                // إنشاء تفاصيل الطلب وربطها بالـ MenuListId
                var orderDetail = new OrderDetails
                {
                    OrderId = order.OrderId,
                    MenuListId = product.ItemsId,  // تعديل المفتاح الأجنبي ليتناسب مع العلاقة الجديدة
                    Quantity = quantity,
                    Price = product.Price,
                    Total = product.Price * quantity,
                    OrderDate = order.OrderDate,
                    ItemName = product.ItemName ?? "Unknown Item",
                    ItemImage = product.ItemImage ?? "default.jpg",
                    TypeName = product.TypeName
                };

                _context.TbOrderDetails.Add(orderDetail);
                await _context.SaveChangesAsync();

                // إعداد بيانات العرض للصفحة النهائية
                var cart = new VwHomePage
                {
                    lstMenuItems = new List<MenuList>
            {
                new MenuList
                {
                    ItemsId = product.ItemsId,
                    ItemName = product.ItemName,
                    ItemImage = product.ItemImage,
                    TypeName = product.TypeName,
                    Price = product.Price,
                    Qty = quantity
                }
            },
                    lstOrders = new List<OrderDetails> { orderDetail },
                    objOrder = order,
                    TotalPrice = order.TotalAmount
                };

                TempData["SuccessMessage"] = "Purchase completed successfully!";
                return View("OrderSuccessful", cart);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
                return RedirectToAction("ProductDetails", new { id = productId });
            }
        }


        // Helper Methods
        private VwHomePage GetCartFromSession(string userId)
        {
            var cartData = HttpContext.Session.GetString($"Cart_{userId}");

            if (string.IsNullOrEmpty(cartData))
            {
                return new VwHomePage(); // ✅ إرجاع كائن جديد لو مفيش بيانات
            }

            try
            {
                var cart = JsonConvert.DeserializeObject<VwHomePage>(cartData);
                return cart ?? new VwHomePage();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error deserializing cart session: {ex.Message}");
                return new VwHomePage();
            }
        }




        private void SaveCartToSession(string userId, VwHomePage cart)
        {
            var cartData = JsonConvert.SerializeObject(cart);
            HttpContext.Session.SetString($"Cart_{userId}", cartData);
        }


    }

}



