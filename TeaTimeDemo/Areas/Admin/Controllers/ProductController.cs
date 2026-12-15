using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
//using TeaTimeDemo.DataAccess.Data;
//using TeaTimeDemo.DataAccess.Repository;
using TeaTimeDemo.DataAccess.Repository.IRepository;
using TeaTimeDemo.Models;
using TeaTimeDemo.Models.ViewModels;
using TeaTimeDemo.Utility;

namespace TeaTimeDemo.Areas.Admin.Controllers
{
    // 本次新增部分 6-44
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Manager)]
    public class ProductController : Controller
    {
        // 本次新增部分
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ProductController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            // 取得所有產品資料
            // 本務修改7-51
            List<Product> objCategoryList = _unitOfWork.Product.GetAll(includeProperties: "Category").ToList();
            return View(objCategoryList);
        }

        // 4-40 新增代碼
        //public IActionResult Create()
        //{
        //    //本次新增部分7-24
        //    //IEnumerable<SelectListItem> CategoryList = _unitOfWork.Category.GetAll().Select(u => new SelectListItem
        //    //{
        //    //    Text = u.Name,
        //    //    Value = u.Id.ToString()
        //    //});
        //    ////ViewBag.CategoryList = CategoryList;
        //    ////ViewData["CategoryList"] = CategoryList;
        //    ProductVM productVM = new()
        //    {
        //        CategoryList = _unitOfWork.Category.GetAll().Select(u => new SelectListItem
        //        {
        //            Text = u.Name,
        //            Value = u.Id.ToString()
        //        }),
        //        Product = new Product()
        //    };
        //    return View(productVM);
        //}
        //上方修改後 7-37
        public IActionResult Upsert(int? id)
        {
            ProductVM productVM = new()
            {
                CategoryList = _unitOfWork.Category.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                }),
                Product = new Product()
            };
        
            if(id == null || id == 0)
            { 
            //執行新增
                return View(productVM);
            }
            else
            {
            //執行編輯
                productVM.Product = _unitOfWork.Product.Get(u => u.Id == id);
                    return View(productVM);

            }    
        }

        // 本次新增部分 4-60
        //[HttpPost]
        //public IActionResult Create(ProductVM productVM)
        //{
        //    // 本次新增部分 4-68
        //    //if (obj.Name == obj.DisplayOrder.ToString())
        //    //{
        //    //    ModelState.AddModelError("Name", "產品名稱不能與顯示順序相同");
        //    //}

        //    //if (_unitOfWork.Product.Get(p => p.DisplayOrder == obj.DisplayOrder) != null)
        //    //{
        //    //    ModelState.AddModelError("DisplayOrder", "此顯示順序已經存在");
        //    //}

        //    if (ModelState.IsValid)
        //    {
        //        _unitOfWork.Product.Add(productVM.Product);
        //        _unitOfWork.Save();

        //        // 本次新增 4-82
        //        TempData["success"] = "產品新增成功!";
        //        return RedirectToAction("Index");
        //    }
        //    else 
        //    {
        //        productVM.CategoryList =
        //        _unitOfWork.Category.GetAll().Select(u => new SelectListItem
        //        { 
        //            Text = u.Name,
        //                Value = u.Id.ToString()
        //        });
        //    }

        //    return View(productVM);
        //}

        // 本次新增 4-72
        //本次新增部分7-38
        [HttpPost]
        public IActionResult Upsert(ProductVM productVM, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                //本次新增7-43
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                if (file != null)
                {     
                    string fileName = Guid.NewGuid().ToString() +
                    Path.GetExtension(file.FileName);
                    string productPath = Path.Combine(wwwRootPath,@"images\product");
                    if (!string.IsNullOrEmpty(productVM.Product.ImageUrl))
                    { 
                        //有新圖片上傳，刪除就圖片
                        var oldImagePath = Path.Combine(wwwRootPath, productVM.Product.ImageUrl.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }
                    using (var fileStream = new FileStream(Path.Combine(productPath, fileName), FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }
                    productVM.Product.ImageUrl = @"\images\product\" + fileName;
                }
                //本次新增部分7-47
                if (productVM.Product.Id == 0)
                {
                    _unitOfWork.Product.Add(productVM.Product);
                }
                else
                {
                    _unitOfWork.Product.Update(productVM.Product);
                }

                _unitOfWork.Save();
                TempData["success"] = "產品新增成功!";
                return RedirectToAction("Index");
            }
            else
            {
                productVM.CategoryList =
                    _unitOfWork.Category.GetAll().Select(u => new SelectListItem
                    {
                        Text = u.Name,
                        Value = u.Id.ToString()
                    });
                    return View(productVM); 
            }
        }


        //public IActionResult Edit(int? id)
        //        {
        //            if (id == null || id == 0)
        //            {
        //                return NotFound();
        //            }

        //            Product? productFromDb = _unitOfWork.Product.Get(u => u.Id == id);

        //            if (productFromDb == null)
        //            {
        //                return NotFound();
        //            }

        //            return View(productFromDb);
        //        }

        //// 本次新增部分 4-78
        //[HttpPost]
        //public IActionResult Edit(Product obj)
        //{
        //    // 檢查名稱與顯示順序是否相同
        //    //if (obj.Name == obj.DisplayOrder.ToString())
        //    //{
        //    //    ModelState.AddModelError("Name", "產品名稱不能與顯示順序相同");
        //    //}

        //    // 檢查顯示順序是否重複（排除目前正在編輯的資料）
        //    //if (_unitOfWork.Product.Get(p => p.DisplayOrder == obj.DisplayOrder && p.Id != obj.Id) != null)
        //    //{
        //    //    ModelState.AddModelError("DisplayOrder", "此顯示順序已經存在");
        //    //}

        //    if (ModelState.IsValid)
        //    {
        //        _unitOfWork.Product.Update(obj);
        //        _unitOfWork.Save();

        //        TempData["success"] = "產品編輯成功!";
        //        return RedirectToAction("Index");
        //    }

        //    return View(obj);
        //}

        //public IActionResult Delete(int? id)
        //{
        //    if (id == null || id == 0)
        //    {
        //        return NotFound();
        //    }

        //    Product? productFromDb = _unitOfWork.Product.Get(u => u.Id == id);

        //    if (productFromDb == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(productFromDb);
        //}

        //[HttpPost, ActionName("Delete")]
        //public IActionResult DeletePost(int? id)
        //{
        //    Product? obj = _unitOfWork.Product.Get(u => u.Id == id);

        //    if (obj == null)
        //    {
        //        return NotFound();
        //    }

        //    _unitOfWork.Product.Remove(obj);
        //    _unitOfWork.Save();

        //    TempData["success"] = "產品刪除成功!";
        //    return RedirectToAction("Index");
        //}
        //本次新增 7-53
        #region API CALLS
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Product> objProductList = _unitOfWork.Product.GetAll(includeProperties: "Category").ToList();
            return Json(new { data = objProductList });
        }

        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            var productToBeDeleted = _unitOfWork.Product.Get(u => u.Id == id);
            if (productToBeDeleted == null)
            {
                return Json(new { success = false, message = "刪除失敗" });
            }
            var oldImagePath = 
            Path.Combine(_webHostEnvironment.WebRootPath, 
            productToBeDeleted.ImageUrl.TrimStart('\\'));
            if (System.IO.File.Exists(oldImagePath))
            {
                System.IO.File.Delete(oldImagePath);
            }
            _unitOfWork.Product.Remove(productToBeDeleted);
            _unitOfWork.Save();
            return Json(new { success = true, message = "刪除成功" });
        }  
        #endregion
    }

}
