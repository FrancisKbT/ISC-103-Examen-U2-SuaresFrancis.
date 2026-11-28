namespace CalculadoraRpn.API.Services
{
    public class PasoEvaluacionResult
    {
        public int Orden { get; set; }
        public string Token { get; set; } = string.Empty;
        public string EstadoPila { get; set; } = string.Empty;
    }

    public class EvaluacionRpnResult
    {
        public bool EsValida { get; set; }
        public decimal? Resultado { get; set; }
        public string? MensajeError { get; set; }
        public List<PasoEvaluacionResult> Pasos { get; set; } = new();
    }
}
