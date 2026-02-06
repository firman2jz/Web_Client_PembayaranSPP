using PembayaranSPPClient.Services;
using PembayaranSPPClient.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PembayaranSPPClient.Controllers
{
    public class SiswaController : Controller
    {
        // GET: Index
        public async Task<ActionResult> Index()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Auth");

            HttpClient client = ApiService.GetClient();
            var response = await client.GetAsync("api/siswa");

            var list = new List<SiswaModel>();
            if (response.IsSuccessStatusCode)
            {
                list = await response.Content.ReadAsAsync<List<SiswaModel>>();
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
        public async Task<ActionResult> Create(SiswaModel model)
        {
            HttpClient client = ApiService.GetClient();

            // Set UserId admin yang sedang login (Foreign Key)
            if (Session["UserId"] != null) model.UserId = (int)Session["UserId"];

            var response = await client.PostAsJsonAsync("api/siswa", model);

            if (response.IsSuccessStatusCode) return RedirectToAction("Index");

            return View(model);
        }

        // GET: Edit
        public async Task<ActionResult> Edit(int id)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Auth");

            HttpClient client = ApiService.GetClient();
            var response = await client.GetAsync($"api/siswa/{id}");

            if (response.IsSuccessStatusCode)
            {
                var model = await response.Content.ReadAsAsync<SiswaModel>();
                return View(model);
            }
            return HttpNotFound();
        }

        // POST: Edit
        [HttpPost]
        public async Task<ActionResult> Edit(int id, SiswaModel model)
        {
            HttpClient client = ApiService.GetClient();
            var response = await client.PutAsJsonAsync($"api/siswa/{id}", model);

            if (response.IsSuccessStatusCode) return RedirectToAction("Index");
            return View(model);
        }

        // DELETE: Hapus Data Siswa
        public async Task<ActionResult> Delete(int id)
        {
            // 1. Cek Login
            if (Session["UserId"] == null) return RedirectToAction("Login", "Auth");

            HttpClient client = ApiService.GetClient();

            // 2. Tembak API DELETE
            HttpResponseMessage response = await client.DeleteAsync($"api/siswa/{id}");

            // 3. Cek Hasilnya
            if (response.IsSuccessStatusCode)
            {
                // Jika API bilang OK (200), tampilkan pesan sukses
                TempData["Success"] = "Data siswa berhasil dihapus!";
            }
            else
            {
                // Jika API bilang Gagal (404, 400, 500), baca pesan errornya
                string errorMessage = await response.Content.ReadAsStringAsync();
                TempData["Error"] = "Gagal menghapus! Server: " + errorMessage;
            }

            // 4. Kembali ke halaman list
            return RedirectToAction("Index");
        }
    }
}