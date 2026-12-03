using Ecomm_project2_1034.DataAccess.Data;
using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Ecomm_project2_1034.Models;
using Ecomm_project2_1034.Utility;
using Microsoft.AspNetCore.Mvc;

namespace Ecomm_project2_1034.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController : Controller
    {
        private readonly IUnitofWork _unitofwork;
        private readonly ApplicationDbContext _context;
        public UserController(IUnitofWork unitofwork, ApplicationDbContext context)
        {
            _unitofwork = unitofwork;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            var userlist = _context.ApplicationUsers.ToList();//Asp net user
            var role = _context.Roles.ToList();//AspnetRoles
            var userRole = _context.UserRoles.ToList();
            foreach (var user in userlist)
            {
                var RoleId = userRole?.FirstOrDefault(u => u?.UserId == user.Id)?.RoleId ?? "1";
                user.Role = role.FirstOrDefault(r => r?.Id == RoleId)?.Name ?? "cs";
                if (user.CompanyId == null)
                {
                    user.Company = new Company()
                    {
                        Name = ""
                    };
                }
                if (user.CompanyId != null)
                {
                    user.Company = new Company()
                    {
                        Name = _unitofwork.Company.get(Convert.ToInt32(user.CompanyId)).Name
                    };

                }
            }
            //remove admin user from list
            var adminuser = userlist.FirstOrDefault(u => u.Role == SD.role_Admin);
            userlist.Remove(adminuser);
            return Json(new { data = userlist });

        }
        [HttpPost]
        public IActionResult LockuUnlock([FromBody] string id)
        {
            bool islocked = false;
            var userindb = _context.ApplicationUsers.FirstOrDefault(u => u.Id == id);
            if (userindb == null)
            {
                return Json(new { success = false, message = "Something Went Wrong" });
            }
                if (userindb != null && userindb.LockoutEnd > DateTime.Now)
                {
                    userindb.LockoutEnd = DateTime.Now;
                    islocked = false;
                }
                else
                {
                    userindb.LockoutEnd = DateTime.Now.AddYears(100);
                    islocked = true;
                }
                _context.SaveChanges();
                return Json(new { success = true, message = islocked == true ? "User Successfully Locked" : "User Successfully Unlocked" });
            }


        }



    }

        #endregion



    



