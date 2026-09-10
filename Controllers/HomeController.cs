using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebToQueue.Models;
using WebToQueue.Services;

namespace WebToQueue.Controllers
{
    public class HomeController : Controller
    {
        private readonly AzureQueueService _queueService;

        public HomeController(AzureQueueService queueService)
        {
            _queueService = queueService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Order order)
        {
            order.OrderId = Guid.NewGuid().ToString();
            await _queueService.SendMessageAsync(order);
            return RedirectToAction("Index");
        }

        /*public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }*/
    }
}