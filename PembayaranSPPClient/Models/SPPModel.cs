using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PembayaranSPPClient.Models
{
    public class SPPModel
    {
        public int SPPId { get; set; }
        public int Tahun { get; set; }
        public decimal Nominal { get; set; }
    }
}