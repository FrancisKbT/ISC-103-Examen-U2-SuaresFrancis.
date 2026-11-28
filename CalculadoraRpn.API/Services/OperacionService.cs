using CalculadoraRpn.API.Database;
using CalculadoraRpn.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalculadoraRpn.API.Services
{
    // Servicio encargado de combinar el motor RPN con la persistencia en SQLite
    public class OperacionService : IOperacionService
    {
        private readonly CalculadoraDbContext _context;
        private readonly IRpnService _rpnService;

        public OperacionService(CalculadoraDbContext context, IRpnService rpnService)
        {
            _context = context;
            _rpnService = rpnService;
        }

        public async Task<OperacionEntity> EvaluarYGuardarAsync(string expresion)
        {
            EvaluacionRpnResult evaluacion = _rpnService.Evaluar(expresion);
            DateTime ahora = DateTime.UtcNow;
            Guid operacionId = Guid.NewGuid();

            // Se guarda toda evaluación en la base de datos, sea válida o inválida
            var operacion = new OperacionEntity
            {
                Id = operacionId,
                CreateDate = ahora,
                Expresion = (expresion ?? string.Empty).Trim(),
                Resultado = evaluacion.Resultado,
                EsValida = evaluacion.EsValida,
                MensajeError = evaluacion.MensajeError,
                Pasos = evaluacion.Pasos.Select(p => new PasoEntity
                {
                    Id = Guid.NewGuid(),
                    CreateDate = ahora,
                    Orden = p.Orden,
                    Token = p.Token,
                    EstadoPila = p.EstadoPila,
                    OperacionId = operacionId
                }).ToList()
            };

            _context.Operaciones.Add(operacion);
            await _context.SaveChangesAsync();

            return operacion;
        }

        public async Task<List<OperacionEntity>> ObtenerHistorialAsync()
        {
            return await _context.Operaciones
                .AsNoTracking()
                .OrderByDescending(o => o.CreateDate)
                .ToListAsync();
        }

        public async Task<OperacionEntity?> ObtenerPorIdAsync(Guid id)
        {
            return await _context.Operaciones
                .AsNoTracking()
                .Include(o => o.Pasos)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<bool> EliminarAsync(Guid id)
        {
            OperacionEntity? operacion = await _context.Operaciones
                .Include(o => o.Pasos)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (operacion == null)
            {
                return false;
            }

            _context.Operaciones.Remove(operacion);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
