using Ecomm_project2_1034.DataAccess.Data;
using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Ecomm_project2_1034.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using Ecomm_project2_1034.Models;
using Stripe;

namespace Ecomm_project2_1034.Areas.Admin.Controllers
{
    [Area("Admin")]
   
    public class OrderController : Controller
    {
        private readonly IUnitofWork _unitofwork;
        public OrderController(IUnitofWork unitofWork)
        {
            _unitofwork = unitofWork;
        }

        public IActionResult AllOrders()
        {
            var orders = _unitofwork.OrderHeader.GetAll();
            return View(orders);
        }
        public IActionResult RepeatOrder(int id)
        {
            // Retrieve the original order
            var originalOrder = _unitofwork.OrderHeader.firstordefault(
                o => o.Id == id,
                includeproperties: "OrderDetails.Product"
            );

            if (originalOrder == null)
            {
                return NotFound();
            }


            var newOrderHeader = new OrderHeader
            {
                Name = originalOrder.Name,
                OrderTotal = originalOrder.OrderTotal,
                PhoneNumber = originalOrder.PhoneNumber,
                City = originalOrder.City,
                State = originalOrder.State,
                PostalCode = originalOrder.PostalCode,
                ShippingDate = originalOrder.ShippingDate,
                StreetAddress = originalOrder.StreetAddress,
                PaymentStatus = originalOrder.PaymentStatus,
                ApplicationUserId = originalOrder.ApplicationUserId,
                OrderDate = DateTime.Now,
                // Initialize the OrderDetails collection
                OrderDetails = new List<OrderDetail>()
            };



            foreach (var detail in originalOrder.OrderDetails)
            {
                var newOrderDetail = new OrderDetail
                {
                    ProductId = detail.ProductId,
                    Count = detail.Count, // Increase quantity if needed
                    Price = detail.Price,
                };

                newOrderHeader.OrderDetails.Add(newOrderDetail);
            }

            // Save the new order header and details to the database
            _unitofwork.OrderHeader.Add(newOrderHeader);
            _unitofwork.Save();

            // Redirect to the payment page (you may need to adjust this)
            return RedirectToAction("OrderConfirmation", "Cart", new { area = "Customer", id = newOrderHeader.Id });


        }


        public IActionResult Details(int id)
        {
            var orderHeader = _unitofwork.OrderHeader.firstordefault(
                u => u.Id == id,
                includeproperties: "OrderDetails.Product"
            );

            if (orderHeader == null)
            {
                return NotFound();
            }

            return View(orderHeader);
        }





    }
}
