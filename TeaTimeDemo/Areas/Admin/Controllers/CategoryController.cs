using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeaTimeDemo.DataAccess.Data;
using TeaTimeDemo.DataAccess.Repository.IRepository;
using TeaTimeDemo.Models;
using TeaTimeDemo.Utility;

namespace TeaTimeDemo.Areas.Admin.Controllers
{
    // 本次新增部分 6-44
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Manager)]
    public class CategoryController : Controller
    {
        // 本次新增部分
        private readonly IUnitOfWork _unitOfWork;

        public CategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            // 取得所有類別資料
            List<Category> objCategoryList = _unitOfWork.Category.GetAll().ToList();
            return View(objCategoryList);
        }

        // 4-40 新增代碼
        public IActionResult Create()
        {
            return View();
        }

        // 本次新增部分 4-60
        [HttpPost]
        public IActionResult Create(Category obj)
        {
            // 本次新增部分 4-68
            if (obj.Name == obj.DisplayOrder.ToString())
            {
                ModelState.AddModelError("Name", "類別名稱不能與顯示順序相同");
            }

            if (_unitOfWork.Category.Get(c => c.DisplayOrder == obj.DisplayOrder) != null)
            {
                ModelState.AddModelError("DisplayOrder", "此顯示順序已經存在");
            }

            if (ModelState.IsValid)
            {
                _unitOfWork.Category.Add(obj);
                _unitOfWork.Save();

                // 本次新增 4-82
                TempData["success"] = "類別新增成功!";
                return RedirectToAction("Index");
            }

            return View(obj);
        }

        // 本次新增 4-72
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            Category? categoryFromDb = _unitOfWork.Category.Get(c => c.Id == id);

            if (categoryFromDb == null)
            {
                return NotFound();
            }

            return View(categoryFromDb);
        }

        // 本次新增部分 4-78
        [HttpPost]
        public IActionResult Edit(Category obj)
        {
            // 檢查名稱與顯示順序是否相同
            if (obj.Name == obj.DisplayOrder.ToString())
            {
                ModelState.AddModelError("Name", "類別名稱不能與顯示順序相同");
            }

            // 檢查顯示順序是否重複（排除目前正在編輯的資料）
            if (_unitOfWork.Category.Get(c => c.DisplayOrder == obj.DisplayOrder && c.Id != obj.Id) != null)
            {
                ModelState.AddModelError("DisplayOrder", "此顯示順序已經存在");
            }

            if (ModelState.IsValid)
            {
                _unitOfWork.Category.Update(obj);
                _unitOfWork.Save();

                TempData["success"] = "類別修改成功!";
                return RedirectToAction("Index");
            }

            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            Category? categoryFromDb = _unitOfWork.Category.Get(c => c.Id == id);

            if (categoryFromDb == null)
            {
                return NotFound();
            }

            return View(categoryFromDb);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? id)
        {
            Category? obj = _unitOfWork.Category.Get(c => c.Id == id);

            if (obj == null)
            {
                return NotFound();
            }

            _unitOfWork.Category.Remove(obj);
            _unitOfWork.Save();

            TempData["success"] = "類別刪除成功!";
            return RedirectToAction("Index");
        }
    }
}
