namespace CalculadoraRpn.API.Operators
{
    public class Suma : OperadorBase
    {
        public Suma() : base("+", "Suma")
        {
        }

        public override decimal Calcular(decimal izquierdo, decimal derecho)
        {
            return izquierdo + derecho;
        }
    }
}
