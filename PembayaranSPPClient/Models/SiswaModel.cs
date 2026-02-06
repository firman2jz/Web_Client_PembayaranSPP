using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PembayaranSPPClient.Models
{
    public class SiswaModel
    {
        public int NIS { get; set; }
        public string NamaSiswa { get; set; }
        public string Kelas { get; set; }
        public string WaliMurid { get; set; }
        public string Alamat { get; set; }
        public int? Telp { get; set; }
        public int? UserId { get; set; }
        public string Password { get; set; }
    }
}