namespace CalculadoraRpn.API.Operators
{
    public class Potencia : OperadorBase
    {
        public Potencia() : base("^", "Potencia")
        {
        }

        public override decimal Calcular(decimal izquierdo, decimal derecho)
        {
            double resultado = Math.Pow((double)izquierdo, (double)derecho);

            if (double.IsInfinity(resultado) || double.IsNaN(resultado))
            {
                throw new OverflowException("El resultado de la potencia está fuera del rango permitido.");
            }

            return (decimal)resultado;
        }
    }
}
