using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PembayaranSPPClient.Models
{
    public class TagihanModel
    {
        public int TagihanId { get; set; }

        // Property untuk Input (POST)
        public int? NIS { get; set; }
        public int? SPPId { get; set; } // PENTING: Tambahkan ini untuk memilih Tahun SPP saat create

        public string Kelas { get; set; }
        public string NamaSiswa { get; set; }
        public string Bulan { get; set; }
        public int? Tahun { get; set; }
        public decimal? Nominal { get; set; }
        public string Status { get; set; } // Belum Lunas / Lunas
    }
}