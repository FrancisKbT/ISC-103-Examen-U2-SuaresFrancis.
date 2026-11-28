namespace CalculadoraRpn.API.Dtos
{
    // Estructura estándar para todas las respuestas de la API
    public class ResponseDto<T>
    {
        public bool Status { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }
}
