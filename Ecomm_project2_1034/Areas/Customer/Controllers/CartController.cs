using Autofac.Core;
using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Ecomm_project2_1034.Models;
using Ecomm_project2_1034.Models.ViewModels;
using Ecomm_project2_1034.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using System.Security.Claims;
using System.Linq;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;


namespace Ecomm_project2_1034.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class CartController : Controller
    {
        private readonly IUnitofWork _unitofWork;
        private static bool isEmailConfirm = false;
        private readonly IEmailSender _emailSender;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ISmsService _smsService;

        public CartController(IUnitofWork unitofwork, IEmailSender emailSender, UserManager<IdentityUser> userManager, ISmsService smsService)
        {
            _userManager = userManager;
            _emailSender = emailSender;
            _unitofWork = unitofwork;
            _smsService = smsService;
        }

        [BindProperty]
        public ShoppingCartVM ShoppingCartVM { get; set; }

        public IActionResult Index(List<int> SelectedItems)
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            if (claims == null)
            {
                ShoppingCartVM = new ShoppingCartVM()
                {
                    ListCart = new List<ShoppingCart>()
                };
                return View(ShoppingCartVM);
            }

            ShoppingCartVM = new ShoppingCartVM()
            {
                ListCart = _unitofWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value, includeproperties: "Product"),
                OrderHeader = new OrderHeader()
            };

            ShoppingCartVM.OrderHeader.OrderTotal = 0;
            ShoppingCartVM.OrderHeader.ApplicationUser = _unitofWork.Application.firstordefault(au => au.Id == claims.Value);

            foreach (var list in ShoppingCartVM.ListCart)
            {
                list.Price = SD.GetPriceBasedQuantity(list.Count, list.Product.Price, list.Product.Price50, list.Product.Price100);
                ShoppingCartVM.OrderHeader.OrderTotal += (list.Count * list.Price);
                if (list.Product.Description.Length > 100)
                {
                    list.Product.Description = list.Product.Description.Substring(0, 99) + "...";
                }
            }

            return View(ShoppingCartVM);
        }


        public IActionResult Plus(int id)
        {
            var cart = _unitofWork.ShoppingCart.get(id);
            if (cart == null)
            {
                return NotFound();
            }
            cart.Count += 1;
            _unitofWork.Save();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Minus(int id)
        {
            var cart = _unitofWork.ShoppingCart.get(id);
            if (cart == null) return NotFound();
            if (cart.Count > 1)
            {
                cart.Count -= 1;
            }
            _unitofWork.Save();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var cart = _unitofWork.ShoppingCart.get(id);
            if (cart == null)
            {
                return NotFound();
            }
            _unitofWork.ShoppingCart.Remove(cart);
            _unitofWork.Save();

            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            var count = _unitofWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value).ToList().Count;
            HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);

            return RedirectToAction(nameof(Index));
        }

        /*  public IActionResult Summary(List<int> SelectedItems, int id)*/
        public IActionResult Summary( int id)
        {
                var claimsIdentity = (ClaimsIdentity)User.Identity;
                var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            

                if (claims == null)
                {
                    return RedirectToAction("Index");
                }

                ShoppingCartVM = new ShoppingCartVM()
                {
                    ListCart = _unitofWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value , includeproperties: "Product"),
                    /* ListCart = _unitofWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value && SelectedItems.Contains(sc.Product.Id), includeproperties: "Product"),*/
                    OrderHeader = new OrderHeader()
                };

                ShoppingCartVM.OrderHeader.ApplicationUser = _unitofWork.Application.firstordefault(au => au.Id == claims.Value);
                ShoppingCartVM.OrderHeader.OrderTotal = 0;

                foreach (var list in ShoppingCartVM.ListCart)
                {
                    list.Price = SD.GetPriceBasedQuantity(list.Count, list.Product.Price, list.Product.Price50, list.Product.Price100);
                    ShoppingCartVM.OrderHeader.OrderTotal += (list.Count * list.Price);
                    if (list.Product.Description.Length > 100)
                    {
                        list.Product.Description = list.Product.Description.Substring(0, 99) + "...";
                    }
                }

                ShoppingCartVM.OrderHeader.Name = ShoppingCartVM.OrderHeader.ApplicationUser.Name;
                ShoppingCartVM.OrderHeader.StreetAddress = ShoppingCartVM.OrderHeader.ApplicationUser.StreetAddtress;
                ShoppingCartVM.OrderHeader.State = ShoppingCartVM.OrderHeader.ApplicationUser.State;
                ShoppingCartVM.OrderHeader.City = ShoppingCartVM.OrderHeader.ApplicationUser.City;
                ShoppingCartVM.OrderHeader.PostalCode = ShoppingCartVM.OrderHeader.ApplicationUser.PostalCode;
                ShoppingCartVM.OrderHeader.PhoneNumber = ShoppingCartVM.OrderHeader.ApplicationUser.PhoneNumber;

                if (!isEmailConfirm)
                {
                    ViewBag.EmailMessage = "Email has been sent to linked Email";
                    ViewBag.EmailCSS = "text-success";
                    isEmailConfirm = false;
                }
                else
                {
                    ViewBag.EmailMessage = "Email Must Confirm To Authorize Customer";
                    ViewBag.EmailCSS = "text-danger";
                }

                return View(ShoppingCartVM);
            }


            [HttpPost]
            [AutoValidateAntiforgeryToken]
            [ActionName("Summary")]
        //public async Task<IActionResult> SummaryPost(string stripeToken,List<int> SelectedItems)
        public async Task<IActionResult> SummaryPost(string stripeToken)
            {
          
                var claimsIdentity = (ClaimsIdentity)User.Identity;
                var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            //if (SelectedItems == null || !SelectedItems.Any())
            //{
                
            //    SelectedItems = new List<int> { 1 }; 
            //}


            ShoppingCartVM.OrderHeader.ApplicationUser = _unitofWork.Application.firstordefault(au => au.Id == claims.Value);
                ShoppingCartVM.ListCart = _unitofWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value, includeproperties: "Product");
                ShoppingCartVM.OrderHeader.OrderStatus = SD.OrderStatusPending;
                ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusPending;
                ShoppingCartVM.OrderHeader.OrderDate = DateTime.Now;
                ShoppingCartVM.OrderHeader.ApplicationUserId = claims.Value;
                _unitofWork.OrderHeader.Add(ShoppingCartVM.OrderHeader);
                _unitofWork.Save();

                foreach (var list in ShoppingCartVM.ListCart)
                {
                    list.Price = SD.GetPriceBasedQuantity(list.Count, list.Product.Price, list.Product.Price50, list.Product.Price100);
                    OrderDetail orderDetail = new OrderDetail()
                    {
                        ProductId = list.ProductId,
                        OrderHeaderId = ShoppingCartVM.OrderHeader.Id,
                        Price = list.Price,
                        Count = list.Count
                    };
                    ShoppingCartVM.OrderHeader.OrderTotal += (list.Price * list.Count);
                    _unitofWork.OrderDetail.Add(orderDetail);
                    _unitofWork.Save();
                }
            
       

                bool paymentSuccessful = false;
                if (stripeToken == null)
                {
                    ShoppingCartVM.OrderHeader.PaymentDueDate = DateTime.Now.AddDays(30).ToString();
                    ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusDelay;
                    ShoppingCartVM.OrderHeader.OrderStatus = SD.OrderStatusApproved;
                    paymentSuccessful = true;
                }
                else
                {
                    var options = new ChargeCreateOptions()
                    {
                        Amount = Convert.ToInt32(ShoppingCartVM.OrderHeader.OrderTotal * 100), // Stripe expects amount in cents
                        Currency = "usd",
                        Description = "Order Id:" + ShoppingCartVM.OrderHeader.Id.ToString(),
                        Source = stripeToken
                    };
                    var service = new ChargeService();
                    Charge charge = service.Create(options);
                    if (charge.BalanceTransactionId == null)
                        ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusRejected;
                    else
                        ShoppingCartVM.OrderHeader.TransactionId = charge.BalanceTransactionId;
                    if (charge.Status.ToLower() == "succeeded")
                    {
                        ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusApproved;
                        ShoppingCartVM.OrderHeader.OrderStatus = SD.OrderStatusApproved;
                        ShoppingCartVM.OrderHeader.OrderDate = DateTime.Now;
                        ShoppingCartVM.OrderHeader.PaymentDate = DateTime.Now.ToString();
                        paymentSuccessful = true;
                    }

                    _unitofWork.Save();
                }

                if (paymentSuccessful)
                {
                    // Send confirmation email
                    var subject = "Order Confirmation";
                    var message = $"Dear {ShoppingCartVM.OrderHeader.ApplicationUser.Name},<br/><br/>" +
                                  "Thank you for your order! Your payment has been processed successfully. " +
                                  $"Your order ID is {ShoppingCartVM.OrderHeader.Id}.<br/><br/>";

                    // Adding product details with images to the email
                    message += "<h3>Order Details:</h3><ul>";

                    foreach (var item in ShoppingCartVM.ListCart)
                    {
                        var product = item.Product;
                        message += $"<li>{product.Title} - Quantity: {item.Count} - Price: ${item.Price}</li>";
                        message += $"<img src='{product.ImageUrl}' alt='{product.Title}' width='100'/><br/>";
                    }

                    message += "</ul><br/>Best regards,<br/>The Shopping App Team";

                    await _emailSender.SendEmailAsync(ShoppingCartVM.OrderHeader.ApplicationUser.Email, subject, message);

                    // Send confirmation SMS
                    //var accountSid = "AC5ba3a85a57a1c716b10bf81b5d020b8f";
                    //var authToken = "fa9764690eb4294fe6d9a648226af5ad";
                    //TwilioClient.Init(accountSid, authToken);

                    //var smsMessage = $"Thank you for your order! Your payment of ₹{ShoppingCartVM.OrderHeader.OrderTotal} has been received. Your order ID is {ShoppingCartVM.OrderHeader.Id}.";
                    //var messageOptions = new CreateMessageOptions(
                    //    new PhoneNumber(ShoppingCartVM.OrderHeader.ApplicationUser.PhoneNumber))
                    //{
                    //    From = new PhoneNumber("+1 4242553647"),
                    //    Body = smsMessage
                    //};

                    //var sms = MessageResource.Create(messageOptions);
                    var shoppingCarts = _unitofWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value && ShoppingCartVM.SelectedItems.Contains(sc.Product.Id)).ToList();
                _unitofWork.ShoppingCart.RemoveRange(shoppingCarts);
            

                }
                _unitofWork.Save();
                return RedirectToAction("OrderConfirmation", "Cart", new { id = ShoppingCartVM.OrderHeader.Id });
            }


        public IActionResult OrderConfirmation(int id)
        {
            return View(id);
        }
    }
}
