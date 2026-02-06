using PembayaranSPPClient.Models;
using PembayaranSPPClient.Services;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PembayaranSPPClient.Controllers
{
    public class SiswaPortalController : Controller
    {
        // Fungsi Bantuan: Cek Login
        private bool IsSiswaLoggedIn()
        {
            return Session["UserId"] != null && Session["Role"]?.ToString() == "Siswa";
        }

        // 1. DASHBOARD
        public async Task<ActionResult> Index()
        {
            if (!IsSiswaLoggedIn()) return RedirectToAction("Login", "Auth");

            string nisString = Session["Username"]?.ToString();

            HttpClient client = ApiService.GetClient();
            var response = await client.GetAsync($"api/siswa/{nisString}");

            if (response.IsSuccessStatusCode)
            {
                var siswa = await response.Content.ReadAsAsync<SiswaModel>();

                // --- [TAMBAHKAN BARIS INI] ---
                // Simpan Nama Lengkap ke Session agar Header Layout bisa membacanya
                Session["NamaLengkap"] = siswa.NamaSiswa;
                // -----------------------------

                return View(siswa);
            }

            return View(new SiswaModel());
        }
        // 2. PROFIL SAYA
        public async Task<ActionResult> Profil()
        {
            if (!IsSiswaLoggedIn()) return RedirectToAction("Login", "Auth");

            string nisString = Session["Username"]?.ToString();
            if (string.IsNullOrEmpty(nisString)) return RedirectToAction("Login", "Auth");

            HttpClient client = ApiService.GetClient();
            var response = await client.GetAsync($"api/siswa/{nisString}");

            if (response.IsSuccessStatusCode)
            {
                var siswa = await response.Content.ReadAsAsync<SiswaModel>();
                return View(siswa);
            }

            ViewBag.Error = "Gagal memuat data profil.";
            return View(new SiswaModel());
        }

        // 3. DATA TAGIHAN
        public async Task<ActionResult> Tagihan()
        {
            if (!IsSiswaLoggedIn()) return RedirectToAction("Login", "Auth");

            string nisString = Session["Username"]?.ToString();

            HttpClient client = ApiService.GetClient();
            var response = await client.GetAsync($"api/tagihan/siswa/{nisString}");

            var list = new List<TagihanModel>();
            if (response.IsSuccessStatusCode)
            {
                list = await response.Content.ReadAsAsync<List<TagihanModel>>();
            }

            return View(list);
        }

        // 4. RIWAYAT PEMBAYARAN
        public async Task<ActionResult> Riwayat()
        {
            if (!IsSiswaLoggedIn()) return RedirectToAction("Login", "Auth");

            string nisString = Session["Username"]?.ToString();

            HttpClient client = ApiService.GetClient();
            var response = await client.GetAsync($"api/pembayaran/siswa/{nisString}");

            var list = new List<PembayaranModel>();
            if (response.IsSuccessStatusCode)
            {
                list = await response.Content.ReadAsAsync<List<PembayaranModel>>();
            }

            return View(list);
        }

        // 5. CETAK BUKTI PEMBAYARAN
        public async Task<ActionResult> CetakBukti(int id)
        {
            if (!IsSiswaLoggedIn()) return RedirectToAction("Login", "Auth");

            HttpClient client = ApiService.GetClient();
            var response = await client.GetAsync($"api/pembayaran/detail/{id}");

            if (response.IsSuccessStatusCode)
            {
                var model = await response.Content.ReadAsAsync<PembayaranModel>();
                return View(model);
            }

            return Content("Data pembayaran tidak ditemukan.");
        }

        // GET: Tampilkan Halaman Ubah Password
        public ActionResult UbahPassword()
        {
            if (!IsSiswaLoggedIn()) return RedirectToAction("Login", "Auth");
            return View();
        }

        // POST: Proses Simpan Password Baru
        [HttpPost]
        public async Task<ActionResult> UbahPassword(string passwordBaru, string konfirmasiPassword)
        {
            if (!IsSiswaLoggedIn()) return RedirectToAction("Login", "Auth");

            // 1. Validasi Input
            if (string.IsNullOrEmpty(passwordBaru) || string.IsNullOrEmpty(konfirmasiPassword))
            {
                TempData["Error"] = "Password tidak boleh kosong!";
                return View();
            }

            if (passwordBaru != konfirmasiPassword)
            {
                TempData["Error"] = "Konfirmasi password tidak cocok!";
                return View();
            }

            try
            {
                // 2. Ambil Data Siswa Saat Ini
                HttpClient client = ApiService.GetClient();
                string nis = Session["Username"]?.ToString();

                var responseGet = await client.GetAsync($"api/siswa/{nis}");

                if (responseGet.IsSuccessStatusCode)
                {
                    var siswa = await responseGet.Content.ReadAsAsync<SiswaModel>();

                    // 3. Update Password-nya saja
                    siswa.Password = passwordBaru;

                    // 4. Kirim Data Update ke API
                    var responsePut = await client.PutAsJsonAsync($"api/siswa/{nis}", siswa);

                    if (responsePut.IsSuccessStatusCode)
                    {
                        TempData["Success"] = "Password berhasil diubah! Silakan ingat password baru Anda.";
                        return RedirectToAction("Profil");
                    }
                    else
                    {
                        TempData["Error"] = "Gagal update password di server.";
                    }
                }
                else
                {
                    TempData["Error"] = "Gagal mengambil data profil siswa.";
                }
            }
            catch (System.Exception ex)
            {
                TempData["Error"] = "Error koneksi: " + ex.Message;
            }

            return View();
        }
    }
}