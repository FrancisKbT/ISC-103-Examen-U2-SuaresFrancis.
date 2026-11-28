using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Entities;
using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Mappers
{
    // Convierte entidades y operadores en DTOs para no exponer directamente las tablas de la base de datos
    public static class OperacionMapper
    {
        public static OperacionDto ToDto(OperacionEntity entidad)
        {
            return new OperacionDto
            {
                Id = entidad.Id,
                Expresion = entidad.Expresion,
                Resultado = entidad.Resultado,
                EsValida = entidad.EsValida,
                MensajeError = entidad.MensajeError,
                CreateDate = entidad.CreateDate
            };
        }

        public static OperacionDetalleDto ToDetalleDto(OperacionEntity entidad)
        {
            return new OperacionDetalleDto
            {
                Id = entidad.Id,
                Expresion = entidad.Expresion,
                Resultado = entidad.Resultado,
                EsValida = entidad.EsValida,
                MensajeError = entidad.MensajeError,
                CreateDate = entidad.CreateDate,
                Pasos = entidad.Pasos
                    .OrderBy(p => p.Orden)
                    .Select(p => new PasoDto
                    {
                        Orden = p.Orden,
                        Token = p.Token,
                        EstadoPila = p.EstadoPila
                    })
                    .ToList()
            };
        }

        public static OperadorDto ToOperadorDto(IOperador operador)
        {
            return new OperadorDto
            {
                Simbolo = operador.Simbolo,
                Nombre = operador.Nombre,
                Descripcion = operador.ObtenerDescripcion()
            };
        }
    }
}
