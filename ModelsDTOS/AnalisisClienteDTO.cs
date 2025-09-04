namespace SistemaCriptomonedas.ModelsDTOS
{
    public class AnalisisClienteDTO { }
    public class AnalisisRespuestaDTO
    {
        public string criptoElegida { get; set; }   
        public decimal cantidadCripto { get; set; }
        public decimal PesosArs { get; set; }
    }

    public class AnalisisResultadoDTO
    {
        public List<AnalisisRespuestaDTO> Criptos { get; set; } = new();
        public decimal TotalArs { get; set; }
    }
}
