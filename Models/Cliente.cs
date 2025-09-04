using System.ComponentModel.DataAnnotations;

namespace SistemaCriptomonedas.Models
{
    public class Cliente
    {
        [Key]
        public int Id { get; set; } 
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Email { get; set; }

        

    }
}
