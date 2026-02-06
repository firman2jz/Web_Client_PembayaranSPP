using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PembayaranSPPClient.Models
{
    public class UserModel
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Role { get; set; } // 'admin' atau 'siswa'
    }
}