using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCAppWithWindowsAuth.Controllers
{
    public class ManagerController : Controller
    {
        // GET: Manager
        [Authorize(Roles ="ManagersGroup")]
        public ViewResult Home()
        {
            return View();
        }
        [AllowAnonymous]
        public ViewResult Help()
        {
            return View();
        }
    }
}