using Microsoft.AspNetCore.Mvc;
using MVCCrud1.Data;
using MVCCrud1.Models;

namespace MVCCrud1.Controllers
{
    public class IPLController : Controller
    {
        private readonly ApplicationDbContext _db;
        public IPLController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var obj = _db.IPLTable.ToList();
            return View(obj);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(IPL ipl)
        {
            _db.IPLTable.Add(ipl);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
           var data= _db.IPLTable.Find(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Edit(IPL ipl)
        {
            _db.IPLTable.Update(ipl);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        //[HttpGet]
        //public IActionResult Delete(int id)
        //{
        //    var data = _db.IPLTable.Find(id);
        //    return View(data);
        //}
        [HttpGet]
        public IActionResult DeleteConfirm(int id)
        {

            var data = _db.IPLTable.Find(id);

            if (data == null)
            {
                return NotFound();
            }
            _db.IPLTable.Remove(data);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
























    }
}
