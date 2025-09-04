using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace SistemaCriptomonedas.Models
{
    public class Transacciones
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string criptoElegida { get; set; } 

        [Required]
        public string Accion { get; set; } 

        [Required]
        public int ClienteId { get; set; }

        [Required]
        [Precision(18, 8)]
        public decimal cantidadCripto { get; set; }
        [Precision(18, 6)]
        public decimal PesosArs { get; set; } 

        [Required]
        public DateTime Date { get; set; }

        public Cliente Cliente { get; set; }
    }
}
