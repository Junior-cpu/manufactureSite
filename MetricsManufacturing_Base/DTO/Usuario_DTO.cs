using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.DTO
{
    public class Usuario_DTO
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;
        [Required]
        [StringLength(30)]
        public string Userflex { get; set; } = string.Empty;
        public int Nivel { get; set; }
        [Required]
        [StringLength(30)]
        public string Role { get; set; } = string.Empty;
    }
}
