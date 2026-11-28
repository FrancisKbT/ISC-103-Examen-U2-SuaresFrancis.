namespace CalculadoraRpn.API.Operators
{
    public abstract class OperadorBase : IOperador
    {
        public string Simbolo { get; }
        public string Nombre { get; }

        protected OperadorBase(string simbolo, string nombre)
        {
            Simbolo = simbolo;
            Nombre = nombre;
        }

        public abstract decimal Calcular(decimal izquierdo, decimal derecho);

        public virtual string ObtenerDescripcion()
        {
            return $"{Nombre} ({Simbolo}): aplica la operación sobre dos operandos.";
        }
    }
}
