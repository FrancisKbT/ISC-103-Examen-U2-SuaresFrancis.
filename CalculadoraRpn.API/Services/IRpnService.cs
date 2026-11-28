using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Services
{
    public interface IRpnService
    {
        EvaluacionRpnResult Evaluar(string expresion);
        IReadOnlyList<IOperador> ObtenerOperadoresSoportados();
    }
}
