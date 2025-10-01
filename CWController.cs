using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Costume_Workshop.Models;

namespace Costume_Workshop.Controllers
{
    public class CWController : Controller
    {
        // GET: CW
        public ActionResult result()
        {
            return View();
        }
        [HttpPost]
        public ActionResult result(Costume c)
        {
            c.bearCost = c.calcBasic();
            c.materialCost = c.calcMaterial();
            c.disc = c.calcDisc();
            c.total = c.calcTotal();
            return View(c);
        }
    }
}