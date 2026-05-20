namespace SistemaReservas.Services.DTOs;

public class EmailDto
{
    public string Para { get; set; } = string.Empty;
    public string Asunto { get; set; } = string.Empty;
    public string Cuerpo { get; set; } = string.Empty;
    public bool EsHtml { get; set; } = true;
}
