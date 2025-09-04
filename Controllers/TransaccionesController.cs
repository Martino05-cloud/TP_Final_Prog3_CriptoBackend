using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaCriptomonedas.Models;
using SistemaCriptomonedas.ModelsDTOS;
using System.Globalization;
using System.Text.Json;

namespace SistemaCriptomonedas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransaccionesController : ControllerBase
    {
        private readonly AppDbContext _Context;
        private readonly HttpClient _httpClient;

        public TransaccionesController(AppDbContext context)
        {
            _Context = context;
            _httpClient = new HttpClient(); 
        }
        [HttpGet("cliente/{id}")]
        public async Task<ActionResult<IEnumerable<TransaccionesRespuestaDTO>>> GetTransaccionesPorCliente(int id)
        {
            var transacciones = await _Context.Transaccion
                .Where(t => t.ClienteId == id)
                .OrderByDescending(t => t.Date)
                .Select(t => new TransaccionesRespuestaDTO
                {
                    Id = t.Id,
                    Accion = t.Accion,
                    criptoElegida = t.criptoElegida,
                    ClienteId = t.ClienteId,
                    cantidadCripto = t.cantidadCripto,
                    PesosArs = t.PesosArs,
                    Date = t.Date
                })
                .ToListAsync();

            return Ok(transacciones);
        }

        private async Task<decimal?> GetPrecioCriptoAsync(string cripto)
        {
            var url = $"https://criptoya.com/api/binance/{cripto}/ars";
            var apiResponse = await _httpClient.GetAsync(url);

            if (!apiResponse.IsSuccessStatusCode)
                return null;

            var json = await apiResponse.Content.ReadAsStringAsync();
            Dictionary<string, decimal>? response;
            try
            {
                response = JsonSerializer.Deserialize<Dictionary<string, decimal>>(json);
            }
            catch
            {
                return null;
            }

            return response != null && response.ContainsKey("totalAsk")
                ? response["totalAsk"]
                : null;
        }

        private async Task<decimal> GetSaldoClienteAsync(int clienteId, string cripto)
        {
            var transacciones = await _Context.Transaccion
                .Where(t => t.ClienteId == clienteId && t.criptoElegida.ToLower() == cripto.ToLower())
                .ToListAsync();

            var compras = transacciones.Where(t => t.Accion == "compra").Sum(t => t.cantidadCripto);
            var ventas = transacciones.Where(t => t.Accion == "venta").Sum(t => t.cantidadCripto);

            return compras - ventas;
        }

        private bool EsTransaccionValida(TransaccionesDTO dto)
        {
            return dto.cantidadCripto > 0 &&
                   !string.IsNullOrEmpty(dto.criptoElegida) &&
                   !string.IsNullOrEmpty(dto.Accion) &&
                   dto.ClienteId > 0;
        }

        [HttpPost]
        public async Task<IActionResult> Post(TransaccionesDTO dto)
        {
            if (!EsTransaccionValida(dto))
                return BadRequest("Datos inválidos");
            var clienteElegido = await _Context.Clientes.FindAsync(dto.ClienteId);
            try
            {
                var cripto = dto.criptoElegida.Trim().ToLower();
                              
                if (dto.Accion.ToLower() == "venta")
                {
                    var saldoActual = await GetSaldoClienteAsync(dto.ClienteId, cripto);
                    if (dto.cantidadCripto > saldoActual)
                        return BadRequest(new
                        {
                            mensaje = $"Saldo insuficiente. El cliente {clienteElegido?.Nombre ?? "desconocido"} dispone de {saldoActual:F2} {cripto}."
                        });
                }

                var precioUnitario = await GetPrecioCriptoAsync(cripto);
                if (precioUnitario == null)
                    return BadRequest(new { mensaje = "No se pudo obtener el precio de la criptomoneda." });

                decimal montoFinal = precioUnitario.Value * dto.cantidadCripto;

                var transaccion = new Transacciones
                {
                    criptoElegida = cripto,
                    Accion = dto.Accion.ToLower(),
                    ClienteId = dto.ClienteId,
                    cantidadCripto = dto.cantidadCripto,
                    PesosArs = montoFinal,
                    Date = dto.Date
                };

                _Context.Transaccion.Add(transaccion);
                await _Context.SaveChangesAsync();

                return Ok(new { mensaje = "Transacción registrada correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al procesar la transacción.", detalle = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransaccionPorId(int id)
        {
            var transaccion = await _Context.Transaccion.FindAsync(id);
            if (transaccion == null)
                return NotFound();

            return Ok(transaccion);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> EditarTransaccion(int id, [FromBody] EditarTransaccionDTO transaccionEditada)
        {
            if (id != transaccionEditada.Id)
                return BadRequest(new { mensaje = "El ID no coincide con la transacción enviada." });

            var transaccionExistente = await _Context.Transaccion.FindAsync(id);
            if (transaccionExistente == null)
                return NotFound(new { mensaje = "Transacción no encontrada." });

            try
            {
                var cripto = transaccionEditada.criptoElegida.Trim().ToLower();

                if (transaccionEditada.Accion.ToLower() == "venta")
                {
                    var saldoActual = await GetSaldoClienteAsync(transaccionExistente.ClienteId, cripto);

                    if (transaccionEditada.cantidadCripto > saldoActual)
                    {
                        return BadRequest(new
                        {
                            mensaje = $"Saldo insuficiente. El cliente dispone de {saldoActual:F2} {cripto}."
                        });
                    }
                }

                var precioUnitario = await GetPrecioCriptoAsync(cripto);
                if (precioUnitario == null)
                    return BadRequest(new { mensaje = "No se pudo obtener el precio de la criptomoneda." });

                decimal montoFinal = precioUnitario.Value * transaccionEditada.cantidadCripto;

                transaccionExistente.criptoElegida = cripto;
                transaccionExistente.Accion = transaccionEditada.Accion.ToLower();
                transaccionExistente.cantidadCripto = transaccionEditada.cantidadCripto;
                transaccionExistente.PesosArs = montoFinal;

                if (transaccionEditada.Date != null)
                    transaccionExistente.Date = transaccionEditada.Date.Value;

                await _Context.SaveChangesAsync();

                return Ok(new { mensaje = "Transacción editada correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al editar la transacción.", detalle = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarTransaccion(int id)
        {
            var transaccion = await _Context.Transaccion.FindAsync(id);
            if (transaccion == null)
                return NotFound();

            _Context.Transaccion.Remove(transaccion);
            await _Context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("analisis/{clienteId}")]
        public async Task<ActionResult<AnalisisResultadoDTO>> GetAnalisisPorCliente(int clienteId)
        {
            var criptosCliente = await _Context.Transaccion
                .Where(t => t.ClienteId == clienteId)
                .Select(t => t.criptoElegida.ToLower())
                .Distinct()
                .ToListAsync();

            if (!criptosCliente.Any())
                return Ok(new AnalisisResultadoDTO()); 

            var resultado = new AnalisisResultadoDTO();

            foreach (var cripto in criptosCliente)
            {
                var saldo = await GetSaldoClienteAsync(clienteId, cripto);

                if (saldo <= 0) continue; 

                var precioUnitario = await GetPrecioCriptoAsync(cripto);
                if (precioUnitario == null) continue; 

                decimal dineroArs = precioUnitario.Value * saldo;

                resultado.Criptos.Add(new AnalisisRespuestaDTO
                {
                    criptoElegida = cripto,
                    cantidadCripto = saldo,
                    PesosArs = dineroArs
                });

                resultado.TotalArs += dineroArs;
            }

            return Ok(resultado);
        }


    }
}
    

