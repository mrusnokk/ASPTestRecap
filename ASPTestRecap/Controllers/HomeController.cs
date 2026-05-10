using ASPTestRecap.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ASPTestRecap.Controllers
{
    public class HomeController : Controller
    {
        public Api _api = new Api();
        public Db _db = new Db();

        [HttpGet]
        public IActionResult Index()
        {

            return View(new Psc());
        }
        [HttpPost]
        public IActionResult Index(Psc model)
        {
            if (ModelState.IsValid) {

                return RedirectToAction("Add",new { psc = model.psc});
            }
            return View(new Psc());
        }
        public async Task<IActionResult> Add(string psc) {

            Zaznam z = await _api.getData(psc);

            ViewBag.content = z;

            return View(z);
        }
        [HttpPost]
        public async Task<IActionResult> Add(Zaznam model)
        {
            if (ModelState.IsValid) {
                _db.Insert(model);
                return RedirectToAction("Index");
            }
            return View(model);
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
    }
}
