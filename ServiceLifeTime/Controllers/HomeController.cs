using System.Diagnostics;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using ServiceLifeTime.Models;
using ServiceLifeTime.Services;

namespace ServiceLifeTime.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ISingletonService _singletonService01;
        private readonly ISingletonService _singletonService02;
        private readonly IScopedService _scopedService01;
        private readonly IScopedService _scopedService02;
        private readonly ITransientService _transientService01;
        private readonly ITransientService _transientService02;

        public HomeController(ILogger<HomeController> logger,
            ISingletonService singletonService01 , ISingletonService singletonService02,
            IScopedService scopedService01, IScopedService scopedService02,
            ITransientService transientService01, ITransientService transientService02) 
        {
            _logger = logger;
            _singletonService01 = singletonService01;
            _singletonService02 = singletonService02;
            _scopedService01 = scopedService01;
            _scopedService02 = scopedService02;
            _transientService01 = transientService01;
            _transientService02 = transientService02;
        }

        public String Index()
        {
            StringBuilder SB = new StringBuilder();
            SB.AppendLine($"Singleton Service 01 = {_singletonService01.GetGuid()}"); // X       X
            SB.AppendLine($"Singleton Service 02 = {_singletonService02.GetGuid()}"); // X       X

            SB.AppendLine($"Scoped Service 01 = {_scopedService01.GetGuid()}"); //Y         C
            SB.AppendLine($"Scoped Service 02 = {_scopedService02.GetGuid()}"); //Y         C


            SB.AppendLine($"Transient Service 01 = {_transientService01.GetGuid()}"); // A       F
            SB.AppendLine($"Transient Service 02 = {_transientService02.GetGuid()}"); // B       J


            return SB.ToString();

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
