using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Test_Repository_UnitOfWork.Models;
using Test_Repository_UnitOfWork.Repository;

namespace Test_Repository_UnitOfWork.Controllers
{
    public class ItemController : Controller
    {
       /* private readonly IRepoItem _repoItem;
        public ItemController(IRepoItem repoItem)
        {
        _repoItem = repoItem;
        }*/

        private readonly IUnitOfItem _unit;
        public ItemController(IUnitOfItem unit)
        {
            _unit = unit;
        }
        public IActionResult Index()
        {
            
            return View(_unit.RepoItem.GetAllItems());
        }
        [HttpGet]
        public IActionResult Create()
        {
          ViewBag.se= _unit.RepoItem.SelectCategories(0);
            return View();
        }
        [HttpPost]
        public IActionResult Create(Item item)
        { 
            
            _unit.RepoItem.AddItem(item);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.se = _unit.RepoItem.SelectCategories(id);
            return View(_unit.RepoItem.GetItemById(id));
        }
        [HttpPost]
        public IActionResult Edit(Item item)
        {
            _unit.RepoItem.UpdateItem(item);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            ViewBag.se = _unit.RepoItem.SelectCategories(id);
            return View(_unit.RepoItem.GetItemById(id));
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult Deleteitem(int id)
        {
            _unit.RepoItem.DeleteItem(id);
            return RedirectToAction("Index");
        }

        }
}
