namespace CalculadoraRpn.API.Operators
{
    public interface IOperador
    {
        string Simbolo { get; }
        string Nombre { get; }
        decimal Calcular(decimal izquierdo, decimal derecho);
        string ObtenerDescripcion();
    }
}
