using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PembayaranSPPClient.Models
{
    public class PembayaranModel
    {
        public int PembayaranId { get; set; }

        // --- INPUT (Untuk kirim data bayar) ---
        public int TagihanId { get; set; }
        public decimal JumlahBayar { get; set; }
        public int AdminId { get; set; }

        // --- OUTPUT (Untuk Tampilan Riwayat) ---
        public DateTime TanggalBayar { get; set; }

        // Info Tambahan dari Relasi
        public string NamaSiswa { get; set; }
        public string Kelas { get; set; }   // <--- Baru
        public string Bulan { get; set; }
        public int Tahun { get; set; }      // <--- Baru
        public string Petugas { get; set; } // <--- Baru (Nama Admin)
    }
}