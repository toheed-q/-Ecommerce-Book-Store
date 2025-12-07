//using FableNest.Models.Models;
//using Microsoft.AspNetCore.Mvc;
//using System.Drawing.Text;
//using Microsoft.AspNetCore.Http;
//using FableNest.DataAccess.Data; //for using session

//namespace FableNest.Controllers
//{
//    public class AccountController : Controller
//    {

//        private readonly ApplicationDBContext _db;
//        public AccountController(ApplicationDBContext db)
//        {
//             _db = db;
//        }
//        public IActionResult Index()
//        {
//            return View();
//        }


//        public IActionResult Dashboard()
//        {
//            if (HttpContext.Session.GetString("UserSession") != null)
//            {
//                ViewBag.MySession = HttpContext.Session.GetString("UserSession").ToString();
//            }
//            else
//            {
//                return RedirectToAction("login");
//            }
//                return View();
//        }

//        public IActionResult Login() 
//        {
//            return View();
//        }
//        [HttpPost]
//        public IActionResult Login(User user)
//        {
//            var myuser = _db.Users.Where(x => x.Email == user.Email && x.PasswordHash == user.PasswordHash).FirstOrDefault();
//            if (myuser != null) 
//            { 
//                HttpContext.Session.SetString("UserSession",myuser.Name);
//                return RedirectToAction("Dashboard");
//            }
//            else
//            {
//                TempData["Message"] = "Login Failed";
//                ModelState.Clear();
//            }
//                return View();

//        }



//        public IActionResult Logout()
//        {
//            if(HttpContext.Session.GetString("UserSession") != null)
//            {
//                HttpContext.Session.Remove("UserSession");
//                return RedirectToAction("Login");
//            }


//            return View();

//        }



//        public IActionResult Register()
//        {
//            return View();
//        }

//        [HttpPost]
//        public IActionResult Register(User user)
//        {
//            if (ModelState.IsValid)
//            {
//                _db.Add(user);
//                _db.SaveChanges();
//            }
//            return View();
//        }



//    }
//}
