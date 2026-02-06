using PembayaranSPPClient.Models;
using PembayaranSPPClient.Services;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PembayaranSPPClient.Controllers
{
    public class PembayaranController : Controller
    {
        // 1. INDEX: Riwayat Transaksi
        public async Task<ActionResult> Index()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Auth");

            HttpClient client = ApiService.GetClient();
            var response = await client.GetAsync("api/pembayaran");
            var list = new List<PembayaranModel>();

            if (response.IsSuccessStatusCode)
            {
                list = await response.Content.ReadAsAsync<List<PembayaranModel>>();
                // [TAMBAHAN] Urutkan dari yang terbaru (ID terbesar)
                list = list.OrderByDescending(x => x.PembayaranId).ToList();
            }
            return View(list);
        }

        // 2. CREATE (Halaman Cari Tagihan)
        public async Task<ActionResult> Create(string nisCari)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Auth");

            ViewBag.TagihanList = new List<TagihanModel>();
            ViewBag.SiswaInfo = null;

            if (!string.IsNullOrEmpty(nisCari))
            {
                HttpClient client = ApiService.GetClient();
                // Ambil Tagihan Khusus Siswa Tersebut (Pakai Endpoint Filter API yang sudah kita buat sebelumnya biar cepat)
                // Kalau API filter belum ada, pakai logika kamu yg lama (Get All -> Filter di sini) tidak apa-apa.

                // Ini logika kamu (Client Side Filtering):
                var response = await client.GetAsync("api/tagihan");

                if (response.IsSuccessStatusCode)
                {
                    var allTagihan = await response.Content.ReadAsAsync<List<TagihanModel>>();

                    int nisAngka = 0;
                    int.TryParse(nisCari, out nisAngka);

                    var tagihanSiswa = allTagihan
                        .Where(t => t.NIS == nisAngka && t.Status == "Belum Lunas")
                        .ToList();

                    ViewBag.TagihanList = tagihanSiswa;

                    if (tagihanSiswa.Count > 0)
                    {
                        ViewBag.SiswaInfo = tagihanSiswa.First().NamaSiswa + " (" + tagihanSiswa.First().Kelas + ")";
                    }
                    else
                    {
                        ViewBag.Error = "Tidak ada tagihan tertunggak untuk NIS tersebut.";
                    }
                }
            }

            return View();
        }

        // 3. PROSES BAYAR (POST)
        // Pastikan nama parameter (TagihanId, Nominal) SAMA PERSIS dengan 'name' di View HTML
        [HttpPost]
        public async Task<ActionResult> ProsesBayar(int TagihanId, decimal Nominal)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Auth");

            var model = new PembayaranModel
            {
                TagihanId = TagihanId,
                JumlahBayar = Nominal,
                AdminId = (int)Session["UserId"]
            };

            HttpClient client = ApiService.GetClient();
            var response = await client.PostAsJsonAsync("api/pembayaran", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Pembayaran berhasil diproses!";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Gagal memproses pembayaran. Cek API.";
            return RedirectToAction("Create"); // Balik ke halaman cari jika gagal
        }
    }
}