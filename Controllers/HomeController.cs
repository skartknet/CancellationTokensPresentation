using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using CancellationTokensPresentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace CancellationTokensPresentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {            
            return View();
        }


        //public IActionResult GenerateReport()
        //{

        //    Thread.Sleep(7000);


        //    ViewBag.Success = true;
        //    return View(viewName: "Index");
        //}



        //public IActionResult GenerateReport(CancellationToken cancellationToken)
        //{
        //    for (int i = 0; i < 10; i++)
        //    {
        //            if (cancellationToken.IsCancellationRequested)
        //                    {
        //                        ViewBag.Cancelled = true;
        //            return View(viewName: "Index");
        //        }

        //        Thread.Sleep(700);
        //    }

        //    ViewBag.Success = true;
        //    return View(viewName: "Index");
        //}




        public async Task<Stream> GenerateReport(CancellationToken cancellationToken)
        {

            HttpContext.RequestAborted
            using var stream = new MemoryStream();
            using var writer = new StreamWriter(stream);
            for (int i = 0; i < 1000; i++)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    // do something here
                }

                await writer.WriteAsync(new StringBuilder("some content here"), cancellationToken);

                Thread.Sleep(100); // Simulate work
            }

            writer.Flush();

            stream.Position = 0;

            return stream;
        }



    }
}
