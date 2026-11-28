namespace CalculadoraRpn.API.Operators
{
    public class Division : OperadorBase
    {
        public Division() : base("/", "División")
        {
        }

        public override decimal Calcular(decimal izquierdo, decimal derecho)
        {
            if (derecho == 0)
            {
                throw new DivideByZeroException("No se puede dividir entre cero.");
            }

            return izquierdo / derecho;
        }

        public override string ObtenerDescripcion()
        {
            return $"{Nombre} ({Simbolo}): divide el operando izquierdo entre el derecho (el divisor no puede ser cero).";
        }
    }
}
