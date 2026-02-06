using PembayaranSPPClient.Models;
using PembayaranSPPClient.Services;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PembayaranSPPClient.Controllers
{
    public class SppController : Controller
    {
        // GET: Index
        public async Task<ActionResult> Index()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Auth");

            HttpClient client = ApiService.GetClient();
            var response = await client.GetAsync("api/spp");

            var list = new List<SPPModel>();
            if (response.IsSuccessStatusCode)
            {
                list = await response.Content.ReadAsAsync<List<SPPModel>>();
            }
            return View(list);
        }

        // GET: Create
        public ActionResult Create()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Auth");
            return View();
        }

        // POST: Create
        [HttpPost]
        public async Task<ActionResult> Create(SPPModel model)
        {
            HttpClient client = ApiService.GetClient();
            var response = await client.PostAsJsonAsync("api/spp", model);

            if (response.IsSuccessStatusCode) return RedirectToAction("Index");

            ViewBag.Error = "Gagal menyimpan (Mungkin tahun sudah ada).";
            return View(model);
        }

        // GET: Edit (INI YANG BARU)
        public async Task<ActionResult> Edit(int id)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Auth");

            HttpClient client = ApiService.GetClient();
            var response = await client.GetAsync($"api/spp/{id}");

            if (response.IsSuccessStatusCode)
            {
                var model = await response.Content.ReadAsAsync<SPPModel>();
                return View(model);
            }
            return HttpNotFound();
        }

        // POST: Edit (INI YANG BARU)
        [HttpPost]
        public async Task<ActionResult> Edit(int id, SPPModel model)
        {
            HttpClient client = ApiService.GetClient();
            var response = await client.PutAsJsonAsync($"api/spp/{id}", model);

            if (response.IsSuccessStatusCode) return RedirectToAction("Index");

            ViewBag.Error = "Gagal mengupdate data.";
            return View(model);
        }

        // DELETE
        public async Task<ActionResult> Delete(int id)
        {
            HttpClient client = ApiService.GetClient();
            await client.DeleteAsync($"api/spp/{id}");
            return RedirectToAction("Index");
        }
    }
}