using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Mappers;
using CalculadoraRpn.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraRpn.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalculadoraController : ControllerBase
    {
        private readonly IOperacionService _operacionService;
        private readonly IRpnService _rpnService;

        public CalculadoraController(IOperacionService operacionService, IRpnService rpnService)
        {
            _operacionService = operacionService;
            _rpnService = rpnService;
        }

        [HttpPost("evaluar")]
        public async Task<ActionResult<ResponseDto<OperacionDetalleDto>>> Evaluar([FromBody] EvaluarExpresionDto dto)
        {
            var entidad = await _operacionService.EvaluarYGuardarAsync(dto.Expresion);
            var detalleDto = OperacionMapper.ToDetalleDto(entidad);

            if (!entidad.EsValida)
            {
                return BadRequest(new ResponseDto<OperacionDetalleDto>
                {
                    Status = false,
                    StatusCode = 400,
                    Message = entidad.MensajeError ?? "La expresión RPN no es válida.",
                    Data = detalleDto
                });
            }

            return Ok(new ResponseDto<OperacionDetalleDto>
            {
                Status = true,
                StatusCode = 200,
                Message = "Expresión evaluada correctamente.",
                Data = detalleDto
            });
        }

        [HttpGet("historial")]
        public async Task<ActionResult<ResponseDto<List<OperacionDto>>>> ObtenerHistorial()
        {
            var entidades = await _operacionService.ObtenerHistorialAsync();
            var listaDto = entidades.Select(OperacionMapper.ToDto).ToList();

            return Ok(new ResponseDto<List<OperacionDto>>
            {
                Status = true,
                StatusCode = 200,
                Message = "Historial obtenido correctamente.",
                Data = listaDto
            });
        }

        [HttpGet("historial/{id:guid}")]
        public async Task<ActionResult<ResponseDto<OperacionDetalleDto>>> ObtenerPorId(Guid id)
        {
            var entidad = await _operacionService.ObtenerPorIdAsync(id);

            if (entidad == null)
            {
                return NotFound(new ResponseDto<OperacionDetalleDto>
                {
                    Status = false,
                    StatusCode = 404,
                    Message = "No se encontró la operación solicitada.",
                    Data = null
                });
            }

            return Ok(new ResponseDto<OperacionDetalleDto>
            {
                Status = true,
                StatusCode = 200,
                Message = "Detalle de operación obtenido correctamente.",
                Data = OperacionMapper.ToDetalleDto(entidad)
            });
        }

        [HttpDelete("historial/{id:guid}")]
        public async Task<ActionResult<ResponseDto<object>>> Eliminar(Guid id)
        {
            bool eliminado = await _operacionService.EliminarAsync(id);

            if (!eliminado)
            {
                return NotFound(new ResponseDto<object>
                {
                    Status = false,
                    StatusCode = 404,
                    Message = "No se encontró la operación a eliminar.",
                    Data = null
                });
            }

            return Ok(new ResponseDto<object>
            {
                Status = true,
                StatusCode = 200,
                Message = "Operación eliminada correctamente.",
                Data = null
            });
        }

        [HttpGet("operadores")]
        public ActionResult<ResponseDto<List<OperadorDto>>> ObtenerOperadores()
        {
            var operadores = _rpnService.ObtenerOperadoresSoportados()
                .Select(OperacionMapper.ToOperadorDto)
                .ToList();

            return Ok(new ResponseDto<List<OperadorDto>>
            {
                Status = true,
                StatusCode = 200,
                Message = "Operadores soportados obtenidos correctamente.",
                Data = operadores
            });
        }
    }
}
