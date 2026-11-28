using System.Globalization;
using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Services
{
    public class RpnService : IRpnService
    {
        private readonly IReadOnlyList<IOperador> _operadores;

        public RpnService(IEnumerable<IOperador> operadores)
        {
            _operadores = operadores.ToList();
        }

        public IReadOnlyList<IOperador> ObtenerOperadoresSoportados()
        {
            return _operadores;
        }

        public EvaluacionRpnResult Evaluar(string expresion)
        {
            var resultado = new EvaluacionRpnResult();

            if (string.IsNullOrWhiteSpace(expresion))
            {
                resultado.EsValida = false;
                resultado.MensajeError = "La expresión no puede estar vacía.";
                return resultado;
            }

            string[] tokens = expresion.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var pila = new Stack<decimal>();
            int orden = 0;

            foreach (string token in tokens)
            {
                orden++;

                if (decimal.TryParse(token, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal numero))
                {
                    pila.Push(numero);
                    resultado.Pasos.Add(new PasoEvaluacionResult
                    {
                        Orden = orden,
                        Token = token,
                        EstadoPila = FormatearPila(pila)
                    });
                    continue;
                }

                IOperador? operador = _operadores.FirstOrDefault(o => o.Simbolo == token);

                if (operador == null)
                {
                    resultado.Pasos.Add(new PasoEvaluacionResult
                    {
                        Orden = orden,
                        Token = token,
                        EstadoPila = FormatearPila(pila)
                    });
                    resultado.EsValida = false;
                    resultado.MensajeError = $"Token desconocido: '{token}'.";
                    return resultado;
                }

                if (pila.Count < 2)
                {
                    resultado.Pasos.Add(new PasoEvaluacionResult
                    {
                        Orden = orden,
                        Token = token,
                        EstadoPila = FormatearPila(pila)
                    });
                    resultado.EsValida = false;
                    resultado.MensajeError = $"Operandos insuficientes para el operador '{token}'.";
                    return resultado;
                }

                decimal derecho = pila.Pop();
                decimal izquierdo = pila.Pop();

                try
                {
                    decimal parcial = operador.Calcular(izquierdo, derecho);
                    pila.Push(parcial);

                    resultado.Pasos.Add(new PasoEvaluacionResult
                    {
                        Orden = orden,
                        Token = token,
                        EstadoPila = FormatearPila(pila)
                    });
                }
                catch (DivideByZeroException ex)
                {
                    resultado.Pasos.Add(new PasoEvaluacionResult
                    {
                        Orden = orden,
                        Token = token,
                        EstadoPila = FormatearPila(pila)
                    });
                    resultado.EsValida = false;
                    resultado.MensajeError = ex.Message;
                    return resultado;
                }
                catch (Exception ex)
                {
                    resultado.Pasos.Add(new PasoEvaluacionResult
                    {
                        Orden = orden,
                        Token = token,
                        EstadoPila = FormatearPila(pila)
                    });
                    resultado.EsValida = false;
                    resultado.MensajeError = $"Error al aplicar '{token}': {ex.Message}";
                    return resultado;
                }
            }

            if (pila.Count > 1)
            {
                resultado.EsValida = false;
                resultado.MensajeError = "La expresión es inválida: quedaron valores sobrantes en la pila.";
                return resultado;
            }

            resultado.EsValida = true;
            resultado.Resultado = pila.Pop();
            return resultado;
        }

        private static string FormatearPila(Stack<decimal> pila)
        {
            if (pila.Count == 0)
            {
                return "[]";
            }

            var elementos = pila.Reverse().Select(v => v.ToString(CultureInfo.InvariantCulture));
            return $"[{string.Join(", ", elementos)}]";
        }
    }
}
