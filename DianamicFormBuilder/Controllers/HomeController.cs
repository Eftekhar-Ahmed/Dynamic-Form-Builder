using DianamicFormBuilder.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using static DianamicFormBuilder.Models.FormDetails;

namespace DianamicFormBuilder.Controllers
{
   
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private ApiRequestClass uc1 = new ApiRequestClass();



        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }


        public async Task<IActionResult> GetForms()
        {
            var pap1 = uc1.setparamforRetriveAllForm();
            string jsondata = await ProcessClass.GetAppJsonData(pap1);
            return Content(jsondata, "application/json");
        }

        public   IActionResult Index()
        {      
            return View();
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
