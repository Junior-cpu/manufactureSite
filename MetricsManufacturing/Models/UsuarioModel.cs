using MetricsManufacturing_Base.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MetricsManufacturing.Models
{
    public class UsuarioModel
    {
        public List<Usuario_DTO> list_users = new List<Usuario_DTO>();
        public Usuario_DTO user = new Usuario_DTO();
    }
}