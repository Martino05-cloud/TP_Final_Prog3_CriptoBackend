namespace SistemaCriptomonedas.ModelsDTOS
{
    public class EditarTransaccionDTO
    {
        public int Id { get; set; }
        public string criptoElegida { get; set; }
        public string Accion { get; set; }
        public decimal cantidadCripto { get; set; }
        public DateTime? Date { get; set; } 
    }
}
