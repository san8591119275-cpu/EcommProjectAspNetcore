using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Ecomm_project2_1034.Models;
using Ecomm_project2_1034.Models.ViewModels;
using Ecomm_project2_1034.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace Ecomm_project2_1034.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private IUnitofWork _unitofWork;

        public HomeController(ILogger<HomeController> logger, IUnitofWork unitofWork)
        {
            _logger = logger;
            _unitofWork = unitofWork;
        }

        public IActionResult Index()
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claims != null)
            {
                var count = _unitofWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value).ToList().Count;
                HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);
            }

            // Trending Section
            var productList = _unitofWork.Product.GetAll(includeproperties: "Category,CoverType")
                .Select(product => new ProductVM
                {
                    Product = product,
                    SalesCount = _unitofWork.OrderDetail.GetProductSalesCount(product.Id),
                    IsDiscontinued = product.IsDiscontinued
                })
                .OrderByDescending(p => p.SalesCount)
                .ToList();

            ViewBag.TrendingProductId = productList.FirstOrDefault()?.Product.Id;
            ViewBag.Products = productList;

            // Price Filtered Sections
            ViewBag.ProductsUnder400 = productList.Where(p => p.Product.Price <= 400).ToList();
            ViewBag.ProductsUnder300 = productList.Where(p => p.Product.Price <= 300).ToList();
            ViewBag.ProductsUnder200 = productList.Where(p => p.Product.Price <= 200).ToList();
            ViewBag.ProductsUnder100 = productList.Where(p => p.Product.Price <= 100).ToList();

            return View(productList);
        }




        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [Authorize]
        public IActionResult Details(int id)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claims != null)
            {
                var count = _unitofWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value).ToList().Count;
                HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);
            }
            var produtInDb = _unitofWork.Product.firstordefault(p => p.Id == id, includeproperties: "Category,CoverType");
            if (produtInDb == null) return NotFound();
            var shoppingCart = new ShoppingCart()
            {
                Product = produtInDb,
                ProductId = produtInDb.Id
            };
            return View(shoppingCart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult Details(ShoppingCart shoppingCart)
        {
            shoppingCart.Id = 0;
            if (ModelState.IsValid)
            {
                var claimsIdentity = (ClaimsIdentity)User.Identity;
                var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
                if (claims == null) return NotFound();
                shoppingCart.ApplicationUserId = claims.Value;

                var shoppingCartInDb = _unitofWork.ShoppingCart.firstordefault
                    (sc => sc.ApplicationUserId == claims.Value && sc.ProductId == shoppingCart.ProductId);

                if (shoppingCartInDb == null)
                    _unitofWork.ShoppingCart.Add(shoppingCart);
                else
                    shoppingCartInDb.Count += shoppingCart.Count;
                _unitofWork.Save();
                return RedirectToAction("Index");
            }
            else
            {
                var produtInDb = _unitofWork.Product.firstordefault(p => p.Id == shoppingCart.Id, includeproperties: "Category,CoverType");
                if (produtInDb == null) return NotFound();
                var shoppingCartEdit = new ShoppingCart()
                {
                    Product = produtInDb,
                    ProductId = produtInDb.Id
                };
                return View(shoppingCartEdit);
            }
        }
    }
}
