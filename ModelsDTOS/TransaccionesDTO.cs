using System.ComponentModel.DataAnnotations;

namespace SistemaCriptomonedas.ModelsDTOS
{
    public class TransaccionesDTO
    {
        public string criptoElegida { get; set; } 
        public string Accion { get; set; }
        public int ClienteId { get; set; }
        public decimal cantidadCripto { get; set; }
        public DateTime Date { get; set; }

        public static ValidationResult ValidarFecha(DateTime fecha, ValidationContext context)
        {
            //if
            return fecha > DateTime.Today
                ? new ValidationResult("La fecha no puede ser futura.")
                : ValidationResult.Success;
        }
    }   
}
