namespace CalculadoraRpn.API.Dtos
{
    public class OperacionDetalleDto : OperacionDto
    {
        public List<PasoDto> Pasos { get; set; } = new();
    }
}
