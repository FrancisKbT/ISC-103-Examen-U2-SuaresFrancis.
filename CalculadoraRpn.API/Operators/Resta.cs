namespace CalculadoraRpn.API.Operators
{
    public class Resta : OperadorBase
    {
        public Resta() : base("-", "Resta")
        {
        }

        public override decimal Calcular(decimal izquierdo, decimal derecho)
        {
            return izquierdo - derecho;
        }
    }
}
