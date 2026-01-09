using Microsoft.AspNetCore.Mvc;

namespace PlansOfWorkWebSite.Controllers;

public class CompletionPlansController : Controller
{
    public ActionResult FillPlans(int id)
    {
        return View("CompletionPlans");
    }
}
