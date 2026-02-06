using System;
using System.Net.Http;
using System.Net.Http.Headers;

namespace PembayaranSPPClient.Services
{
    public class ApiService
    {
        // 1. Base URL diarahkan ke Port API (44325) yang sudah Anda konfirmasi.
        // PENTING: Hanya sampai tanda miring "/", JANGAN ditambah "api/auth/login" lagi.
        private static readonly string baseUrl = "https://localhost:44325/";

        public static HttpClient GetClient()
        {
            // 2. KODE BYPASS SSL (PENTING!)
            // Kode ini membuat aplikasi mengabaikan error sertifikat localhost
            HttpClientHandler handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

            // Masukkan handler ke dalam client
            HttpClient client = new HttpClient(handler);

            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            return client;
        }
    }
}