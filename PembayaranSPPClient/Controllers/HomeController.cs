using PembayaranSPPClient.Models;
using PembayaranSPPClient.Services;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PembayaranSPPClient.Controllers
{
    public class HomeController : Controller
    {
        public async Task<ActionResult> Index()
        {
            // Cek Login (Opsional, kalau mau dashboard wajib login)
            if (Session["UserId"] == null) return RedirectToAction("Login", "Auth");

            var model = new DashboardModel();

            // Panggil API Dashboard
            HttpClient client = ApiService.GetClient();
            var response = await client.GetAsync("api/dashboard");

            if (response.IsSuccessStatusCode)
            {
                model = await response.Content.ReadAsAsync<DashboardModel>();
            }

            return View(model);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
    }
}