using PembayaranSPPClient.Models;
using PembayaranSPPClient.Services;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PembayaranSPPClient.Controllers
{
    public class AuthController : Controller
    {
        // GET: Login
        public ActionResult Login()
        {
            // Cek jika user masih ada sisa login (Session belum habis)
            if (Session["UserId"] != null)
            {
                string role = Session["Role"]?.ToString();

                if (role == "Admin")
                    return RedirectToAction("Index", "Home");

                // [PERBAIKAN 1] Jika Siswa sudah login, lempar ke Dashboard Siswa
                if (role == "Siswa")
                    return RedirectToAction("Index", "SiswaPortal");
            }

            return View();
        }

        // POST: Login
        [HttpPost]
        public async Task<ActionResult> Login(UserLoginModel model)
        {
            // Validasi Input
            if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
            {
                ViewBag.Error = "Username dan Password harus diisi";
                return View(model);
            }

            HttpClient client = ApiService.GetClient();

            // Kirim data ke API
            var response = await client.PostAsJsonAsync("api/auth/login", model);

            if (response.IsSuccessStatusCode)
            {
                // Baca data user dari API
                var user = await response.Content.ReadAsAsync<UserModel>();

                // Simpan data penting ke Session
                Session["UserId"] = user.UserId;
                Session["Username"] = user.Username; // Ini isinya NIS
                Session["Role"] = user.Role;

                // Karena Password siswa adalah Namanya, kita simpan input password ke Session
                if (user.Role == "Siswa")
                {
                    Session["Password"] = model.Password;
                }

                // [PERBAIKAN UTAMA DISINI] Redirect sesuai Role
                if (user.Role == "Admin")
                {
                    return RedirectToAction("Index", "Home");
                }
                else if (user.Role == "Siswa")
                {
                    // SEKARANG: Arahkan ke Dashboard Siswa yang benar
                    return RedirectToAction("Index", "SiswaPortal");
                }

                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error = "Username atau Password salah!";
                return View(model);
            }
        }

        // Logout
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }

        // Fungsi WelcomeSiswa SUDAH DIHAPUS karena tidak dipakai lagi
    }
}