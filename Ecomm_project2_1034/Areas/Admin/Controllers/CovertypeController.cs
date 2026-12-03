using Dapper;
using Ecomm_project2_1034.DataAccess.Repository;
using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Ecomm_project2_1034.Models;
using Ecomm_project2_1034.Utility;
using Microsoft.AspNetCore.Mvc;

namespace Ecomm_project2_1034.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CovertypeController : Controller
    {
        private readonly IUnitofWork _unitofWork;
        public CovertypeController(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;
        }
        public IActionResult Index()
        {
            return View();
        }

        #region API CALLS
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var coverTypes = _unitofWork.sP_Call.List<Covertype>(SD.Proc_GetCoverTypes);
                if (coverTypes == null)
                {
                    return Json(new { success = false, message = "No data found." });
                }
                return Json(new { success = true, data = coverTypes });
            }
            catch (Exception ex)
            {
                // Log the exception (consider using a logging framework)
                return Json(new { success = false, message = ex.Message });
            }
        }


        public IActionResult Delete(int id)
        {
            DynamicParameters dynamic = new DynamicParameters();
            dynamic.Add("id", id);
            var Deleteindb = _unitofWork.sP_Call.OneRecord<Covertype>(SD.Proc_GetCoverType, dynamic);
            if (Deleteindb == null)
                return Json(new { success = false, message = "Something went wrong" });

            _unitofWork.sP_Call.Execute(SD.Proc_DeleteCoverType, dynamic);
            _unitofWork.Save();
            return Json(new { success = true, message = "Data deleted successfully" });
        }

        #endregion

        public IActionResult Upsert(int? id)
        {
            Covertype covertype = new Covertype();
            if (id == null)
                return View(covertype); // Create case

            DynamicParameters Dyn = new DynamicParameters();
            Dyn.Add("id", id);
            covertype = _unitofWork.sP_Call.OneRecord<Covertype>(SD.Proc_GetCoverType, Dyn);
            if (covertype == null)
                return NotFound();

            return View(covertype);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Covertype covertype)
        {
            if (covertype == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(covertype);

            DynamicParameters Dyn = new DynamicParameters();
            Dyn.Add("Name", covertype.Name);
            if (covertype.Id == 0)
            {
                _unitofWork.sP_Call.Execute(SD.Proc_CreateCoverType, Dyn);
            }
            else
            {
                Dyn.Add("id", covertype.Id);
                _unitofWork.sP_Call.Execute(SD.Proc_UpdateCoverType, Dyn);
            }
            _unitofWork.Save();
            return RedirectToAction("Index");
        }
    }
}
