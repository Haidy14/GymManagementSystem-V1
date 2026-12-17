using GymManagementSystemOnline.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemOnline.Controllers
{
    public class Plancontroller : Controller
    {



        private GymDbContext dbContext = new GymDbContext(); // Resolved By DI

        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.ToListAsync();

            return View(plans);
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}


        //baseUrl/Plan/IndexTest
        public IActionResult IndexTest ()
        {
            return View();

            // return View();  //return View with same action Name : Views/Plan/IndexTest.cshtml

            //return View("Test"); //return View with Name is test : Views / Plan / Test.cshtml

            //return View(new Member() { Id=10})
        }
    }
}
