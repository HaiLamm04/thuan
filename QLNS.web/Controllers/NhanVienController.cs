using Microsoft.AspNetCore.Mvc;

namespace QLNS.web.Controllers
{
    public class NhanVienController : Controller // : kế thừa
    {
        public IActionResult Index()
        {
            return View();
        }
     
    }
}
