using PembayaranSPPClient.Models;
using PembayaranSPPClient.Services;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PembayaranSPPClient.Controllers
{
    public class TagihanController : Controller
    {
        // GET: Index (Daftar Tagihan)
        public async Task<ActionResult> Index()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Auth");

            HttpClient client = ApiService.GetClient();
            var response = await client.GetAsync("api/tagihan");

            var list = new List<TagihanModel>();
            if (response.IsSuccessStatusCode)
            {
                list = await response.Content.ReadAsAsync<List<TagihanModel>>();
            }
            return View(list);
        }

        // GET: Create (Form Buat Tagihan)
        public async Task<ActionResult> Create()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Auth");

            // KITA HANYA BUTUH LIST SISWA (SPP ditentukan otomatis oleh API)
            HttpClient client = ApiService.GetClient();
            var resSiswa = await client.GetAsync("api/siswa");
            if (resSiswa.IsSuccessStatusCode)
            {
                ViewBag.SiswaList = await resSiswa.Content.ReadAsAsync<List<SiswaModel>>();
            }

            return View();
        }

        // POST: Create (Kirim Data Tagihan)
        [HttpPost]
        public async Task<ActionResult> Create(TagihanModel model)
        {
            HttpClient client = ApiService.GetClient();

            // Kirim data ke API (API akan otomatis tentukan Tahun & Nominal berdasarkan Kelas Siswa)
            var response = await client.PostAsJsonAsync("api/tagihan", model);

            if (response.IsSuccessStatusCode) return RedirectToAction("Index");

            // JIKA GAGAL (Misal duplikat), LOAD LAGI LIST SISWA AGAR DROPDOWN TIDAK KOSONG
            var resSiswa = await client.GetAsync("api/siswa");
            if (resSiswa.IsSuccessStatusCode)
                ViewBag.SiswaList = await resSiswa.Content.ReadAsAsync<List<SiswaModel>>();

            // Tampilkan pesan error dari API ke layar
            ViewBag.Error = "Gagal membuat tagihan. " + await response.Content.ReadAsStringAsync();
            return View(model);
        }

        // DELETE: Hapus Tagihan
        public async Task<ActionResult> Delete(int id)
        {
            HttpClient client = ApiService.GetClient();
            await client.DeleteAsync($"api/tagihan/{id}");
            return RedirectToAction("Index");
        }
    }
}