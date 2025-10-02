using MetricsManufacturing_Base.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MetricsManufacturing.Models
{
    public class UserModel
    {
        public List<Gestor_DTO> list_user = new List<Gestor_DTO>();
        public Gestor_DTO Dto_user = new Gestor_DTO();
    }
}