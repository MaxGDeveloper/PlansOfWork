using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PlansOfWorkWebSite.Controllers
{
    public class AddPlanController : Controller
    {
        // GET: AddPlanController
        public ActionResult CreateForWorker(int id)
        {
            Console.WriteLine(id);
            return View("CreatePlan");
        }

        // GET: AddPlanController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AddPlanController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AddPlanController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AddPlanController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AddPlanController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AddPlanController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AddPlanController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
