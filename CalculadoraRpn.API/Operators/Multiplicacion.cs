namespace CalculadoraRpn.API.Operators
{
    public class Multiplicacion : OperadorBase
    {
        public Multiplicacion() : base("*", "Multiplicación")
        {
        }

        public override decimal Calcular(decimal izquierdo, decimal derecho)
        {
            return izquierdo * derecho;
        }
    }
}
