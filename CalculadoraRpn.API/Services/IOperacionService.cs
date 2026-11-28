using CalculadoraRpn.API.Entities;

namespace CalculadoraRpn.API.Services
{
    public interface IOperacionService
    {
        Task<OperacionEntity> EvaluarYGuardarAsync(string expresion);
        Task<List<OperacionEntity>> ObtenerHistorialAsync();
        Task<OperacionEntity?> ObtenerPorIdAsync(Guid id);
        Task<bool> EliminarAsync(Guid id);
    }
}
