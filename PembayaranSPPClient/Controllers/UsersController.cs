using PembayaranSPPClient.Services;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PembayaranSPPClient.Controllers
{
    public class UsersController : Controller
    {
        // GET: Tampilkan Halaman Input NIS
        public ActionResult CreateSiswa()
        {
            // Cek Login & Role Admin
             if (Session["UserId"] == null) return RedirectToAction("Login", "Auth");
             if (Session["Role"]?.ToString() != "Admin") return RedirectToAction("Index", "Home");

            return View();
        }

        // POST: Kirim NIS ke API
        [HttpPost]
        public async Task<ActionResult> CreateSiswa(int nis)
        {
            HttpClient client = ApiService.GetClient();

            // Kirim data NIS (int) ke API
            var response = await client.PostAsJsonAsync("api/users/generate-siswa", nis);

            if (response.IsSuccessStatusCode)
            {
                // Baca pesan sukses dari API
                string message = await response.Content.ReadAsStringAsync();
                ViewBag.Success = message.Replace("\"", ""); // Hapus tanda kutip json
            }
            else
            {
                // Baca pesan error dari API
                string error = await response.Content.ReadAsStringAsync();
                ViewBag.Error = "Gagal: " + error.Replace("\"", "");
            }

            return View();
        }
    }
}