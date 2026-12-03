using Ecomm_project2_1034.DataAccess.Repository;
using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Ecomm_project2_1034.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Ecomm_project2_1034.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly IUnitofWork _unitofWork;
        public CategoryController(IUnitofWork  unitofWork)
        {
            _unitofWork = unitofWork;
        }

        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        [HttpGet]
        public ActionResult GetAll()
        {
            var CategoryList = _unitofWork.Category.GetAll();
            return Json(new {data=CategoryList }); 
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var deleteindb = _unitofWork.Category.get(id);
            if (deleteindb == null)
                return Json(new { success = false, message = "something went wrong" });
            _unitofWork.Category.Remove(deleteindb);
            _unitofWork.Save();
            return Json(new { success = true, message = "data Deleted Succesfully" });
        }
        #endregion
        public IActionResult Upsert(int? Id)
        {
            Category category = new Category();
            if (Id == null) return View(category);//create design code 
            category = _unitofWork.Category.get(Id.GetValueOrDefault()); 
            if (category == null) return NotFound();
            return View(category);
        }
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        
        public IActionResult Upsert(Category category)
        {
            if (category == null) return NotFound();
            if (!ModelState.IsValid)return View(category);
            if (category.Id == 0)
            {
                _unitofWork.Category.Add(category);
            }
            else
            {
                _unitofWork.Category.update(category);
            }

                _unitofWork.Save();

            return RedirectToAction(nameof(Index));
            
        }
      
        
    }
    
      
}
