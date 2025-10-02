using MetricsManufacturing_Base.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MetricsManufacturing.Models
{
    public class UserLoginModel
    {
        public UserLogin ul = new UserLogin();
        public List<UserLogin> listFD = new List<UserLogin>();
        public string User { get; set; }
        public string Password { get; set; }

        public string role = "ADM";
        public long idGestor { get; set; }
    }
}