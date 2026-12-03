using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Ecomm_project2_1034.Models;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol;

namespace Ecomm_project2_1034.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CompanyController : Controller
    {
        private readonly IUnitofWork _unitofwork;
        public CompanyController(IUnitofWork unitofwork)
        {
            _unitofwork = unitofwork;
        }

        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(new {data=_unitofwork.Company.GetAll()});
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var Deleteindb = _unitofwork.Company.get(id);
            if (Deleteindb == null)
                return Json(new { success = false, message = "Something Went wrong" });
            else
                _unitofwork.Company.Remove(Deleteindb);
            _unitofwork.Save();
            return Json(new { success = true, message = "Data Deleted Successfully" });
        }
        #endregion
        public IActionResult Upsert(int? id)
        {
            Company company=new Company();
            if (id==null) return View(company);//create code
            company=_unitofwork.Company.get(id.GetValueOrDefault());
            if (company==null)return NotFound();
                return View(company);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Company company)
        {
            if (company == null) return NotFound();
            if (!ModelState.IsValid)  return View(company);
            if (company.Id == 0)
            {
                _unitofwork.Company.Add(company);
            }
            else
            {
                _unitofwork.Company.update(company);
            }
            _unitofwork.Save();
            return RedirectToAction(nameof(Index));
        }
    }
}
