using Ecomm_project2_1034.DataAccess.Repository;
using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Ecomm_project2_1034.Models;
using Ecomm_project2_1034.Models.ViewModels;
using Ecomm_project2_1034.Utility;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IUnitofWork _unitofWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IEmailSender _emailSender;
        private readonly ISmsService _smsService;

        public ProductController(IUnitofWork unitofWork, IWebHostEnvironment webHostEnvironment, IEmailSender emailSender, ISmsService smsService)
        {
            _unitofWork = unitofWork;
            _webHostEnvironment = webHostEnvironment;
            _emailSender = emailSender;
            _smsService = smsService;
        }

        public IActionResult Index()
        {
            return View();
        }

        #region APIs

        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(new { data = _unitofWork.Product.GetAll() });
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var product = _unitofWork.Product.get(id);
            if (product == null)
                return Json(new { success = false, message = "Something went wrong" });

            var imagePath = Path.Combine(_webHostEnvironment.WebRootPath, product.ImageUrl.Trim('\\'));
            if (System.IO.File.Exists(imagePath))
            {
                System.IO.File.Delete(imagePath);
            }

            _unitofWork.Product.Remove(product);
            _unitofWork.Save();
            return Json(new { success = true, message = "Data deleted Successfully" });
        }

        [HttpPost]
        public async Task<IActionResult> Discontinue(int id)
        {
            var product = _unitofWork.Product.get(id);
            if (product == null)
            {
                return Json(new { success = false, message = "Product not found." });
            }

            // Mark product as discontinued
            product.IsDiscontinued = true;
            _unitofWork.Save();

            // Get users with pending payments or items in the cart for this product
            var users = GetUsersWithPendingPaymentsOrItemsInCart(product.Id);

            // Send email and SMS notifications in parallel
            var emailTasks = users.Select(user => SendEmailNotification(user, product, "discontinued"));
            var smsTasks = users.Select(user => SendSmsNotification(user, product, "discontinued"));

            await Task.WhenAll(emailTasks.Concat(smsTasks));

            return Json(new { success = true, message = "Product discontinued and notifications sent." });
        }

        [HttpPost]
        public async Task<IActionResult> Continue(int id)
        {
            var product = _unitofWork.Product.get(id);
            if (product == null)
            {
                return Json(new { success = false, message = "Product not found." });
            }

            // Mark product as continued (available again)
            product.IsDiscontinued = false;
            _unitofWork.Save();

            // Get users with pending payments or items in the cart for this product
            var users = GetUsersWithPendingPaymentsOrItemsInCart(product.Id);

            // Send email and SMS notifications in parallel
            var emailTasks = users.Select(user => SendEmailNotification(user, product, "continued"));
            var smsTasks = users.Select(user => SendSmsNotification(user, product, "continued"));

            await Task.WhenAll(emailTasks.Concat(smsTasks));

            return Json(new { success = true, message = "Product continued and notifications sent." });
        }

        private IEnumerable<ApplicationUser> GetUsersWithPendingPaymentsOrItemsInCart(int productId)
        {
            var usersWithPendingPayments = _unitofWork.OrderHeader.GetAll(
                o => o.PaymentStatus == SD.PaymentStatusPending && o.OrderDetails.Any(d => d.ProductId == productId),
                includeproperties: "ApplicationUser"
            ).Select(o => o.ApplicationUser);

            var usersWithItemsInCart = _unitofWork.ShoppingCart.GetAll(
                c => c.ProductId == productId,
                includeproperties: "ApplicationUser"
            ).Select(c => c.ApplicationUser);

            return usersWithPendingPayments.Union(usersWithItemsInCart).Distinct();
        }

        private async Task SendEmailNotification(ApplicationUser user, Product product, string action)
        {
            try
            {
                string subject = action == "discontinued"
                    ? $"Product Discontinued: {product.Title}"
                    : $"Product Available Again: {product.Title}";

                string message = action == "discontinued"
                    ? $"Dear {user.UserName},\n\nWe regret to inform you that the product '{product.Title}' is no longer being manufactured by the vendor. Please review your cart or pending orders accordingly.\n\nSorry for the inconvenience.\n\nThank you."
                    : $"Dear {user.UserName},\n\nWe are excited to inform you that the product '{product.Title}' is now available again! You can proceed with your cart or pending orders.\n\nThank you for your patience.\n\nHappy shopping!";

                await _emailSender.SendEmailAsync(user.Email, subject, message);
            }
            catch (Exception ex)
            {
                // Log the exception for troubleshooting
                // Example: _logger.LogError(ex, $"Failed to send email to {user.Email}");
            }
        }

        private async Task SendSmsNotification(ApplicationUser user, Product product, string action)
        {
            try
            {
                string message = action == "discontinued"
                    ? $"Dear {user.UserName}, the product '{product.Title}' is discontinued. Please check your cart or pending orders."
                    : $"Dear {user.UserName}, the product '{product.Title}' is available again! Proceed with your cart or pending orders.";

                await _smsService.SendSmsAsync(user.PhoneNumber, message);
            }
            catch (Exception ex)
            {
                // Log the exception for troubleshooting
                // Example: _logger.LogError(ex, $"Failed to send SMS to {user.PhoneNumber}");
            }
        }

        #endregion

        public IActionResult Upsert(int? id)
        {
            ProductVM productVM = new ProductVM()
            {
                Product = new Product(),
                CategoryList = _unitofWork.Category.GetAll().Select(cl => new SelectListItem()
                {
                    Text = cl.Name,
                    Value = cl.Id.ToString()
                }),
                CovertypeList = _unitofWork.CoverType.GetAll().Select(ct => new SelectListItem()
                {
                    Text = ct.Name,
                    Value = ct.Id.ToString()
                }),
            };

            if (id == null) return View(productVM);

            productVM.Product = _unitofWork.Product.get(id.GetValueOrDefault());
            if (productVM.Product == null) return NotFound();

            return View(productVM);
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public IActionResult Upsert(ProductVM productVM)
        {
            if (ModelState.IsValid)
            {
                var webroutepath = _webHostEnvironment.WebRootPath;
                var files = HttpContext.Request.Form.Files;

                if (files.Count() > 0)
                {
                    var filename = Guid.NewGuid().ToString();
                    var extension = Path.GetExtension(files[0].FileName);
                    var uploads = Path.Combine(webroutepath, @"images\Product");

                    if (productVM.Product.Id != 0)
                    {
                        var imageexists = _unitofWork.Product.get(productVM.Product.Id).ImageUrl;
                        productVM.Product.ImageUrl = imageexists;
                    }

                    if (!string.IsNullOrEmpty(productVM.Product.ImageUrl))
                    {
                        var imagepath = Path.Combine(webroutepath, productVM.Product.ImageUrl.Trim('\\'));
                        if (System.IO.File.Exists(imagepath))
                        {
                            System.IO.File.Delete(imagepath);
                        }
                    }

                    using (var filesStream = new FileStream(Path.Combine(uploads, filename + extension), FileMode.Create))
                    {
                        files[0].CopyTo(filesStream);
                    }

                    productVM.Product.ImageUrl = @"\images\Product\" + filename + extension;
                }

                if (productVM.Product.Id == 0)
                    _unitofWork.Product.Add(productVM.Product);
                else
                    _unitofWork.Product.update(productVM.Product);

                _unitofWork.Save();
                return RedirectToAction(nameof(Index));
            }
            else
            {
                productVM = new ProductVM()
                {
                    Product = new Product(),
                    CategoryList = _unitofWork.Category.GetAll().Select(cl => new SelectListItem()
                    {
                        Text = cl.Name,
                        Value = cl.Id.ToString()
                    }),
                    CovertypeList = _unitofWork.CoverType.GetAll().Select(ct => new SelectListItem()
                    {
                        Text = ct.Name,
                        Value = ct.Id.ToString()
                    }),
                };

                if (productVM.Product.Id != 0)
                {
                    productVM.Product = _unitofWork.Product.get(productVM.Product.Id);
                }
            }

            return View(productVM);
        }
    }
}
