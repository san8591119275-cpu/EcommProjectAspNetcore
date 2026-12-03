using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Ecomm_project2_1034.Models;
using Ecomm_project2_1034.Models.ViewModels;
using Ecomm_project2_1034.Utility;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ecomm_project2_1034.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class StockController : Controller
    {
        private readonly IEmailSender _emailSender;
        private readonly ISmsService _smsService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IUnitofWork _unitofWork;
        public StockController(IUnitofWork unitofWork,IEmailSender emailSender,ISmsService smsService,IWebHostEnvironment webHostEnvironment)
        {
            _unitofWork = unitofWork;
            _smsService = smsService;
            _emailSender = emailSender;
            _webHostEnvironment = webHostEnvironment;
        }
        public IActionResult Index()
        {
            var orders = _unitofWork.OrderHeader.GetAll(includeproperties: "OrderDetails.Product");

            var outOfStockProducts = orders
                .SelectMany(o => o.OrderDetails)
                .Where(od => od.Product.IsDiscontinued)
                .Select(od => new OutOfStockProductViewModel
                {
                    OrderId = od.OrderHeaderId,
                    ProductName = od.Product.Title ?? "Unknown Product",
                    ProductId = od.Product.Id,
                    IsDiscontinued = od.Product.IsDiscontinued
                }).ToList();

            return View(outOfStockProducts);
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
    }
}
