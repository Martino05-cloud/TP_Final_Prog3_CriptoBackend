using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace SistemaCriptomonedas.ModelsDTOS
{
    public class TransaccionesRespuestaDTO
    {
        public int Id { get; set; }
        public string Accion { get; set; }    
        public string criptoElegida { get; set; }   
        public int ClienteId { get; set; }
        public decimal cantidadCripto { get; set; }
        public decimal PesosArs { get; set; }
        public DateTime Date { get; set; }

    }
}
