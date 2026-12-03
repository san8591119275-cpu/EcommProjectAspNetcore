using Ecomm_project2_1034.Models;
using Ecomm_project2_1034.Utility;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class OtpControllers : Controller
    {
        private readonly ISmsService _smsService;

        public OtpControllers(ISmsService smsService)
        {
            _smsService = smsService;
        }

     

        [HttpPost]
        public async Task<IActionResult> SendOtp(string phoneNumber)
        {
            var otp = OtpGenerator.GenerateOtp();
            TempData["Otp"] = otp;
            TempData["PhoneNumber"] = phoneNumber;
            await _smsService.SendSmsAsync(phoneNumber, $"Your OTP is: {otp}");

            return RedirectToAction("VerifyOtp");
        }

        [HttpGet]
        public IActionResult VerifyOtp()
        {
            return View();
        }

        [HttpPost]
        public IActionResult VerifyOtp(string enteredOtp)
        {
            var otp = TempData["Otp"]?.ToString();
            if (otp == enteredOtp)
            {
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            ModelState.AddModelError(string.Empty, "Invalid OTP.");
            return View();
        }
    }
}
