namespace SistemaReservas.Domain.Entities;

public class DetalleReserva
{
    public int Id { get; set; }
    public int ReservaId { get; set; }
    public int AlojamientoId { get; set; }
    public decimal ValorNoche { get; set; }
    public int NumeroNoches { get; set; }
    public decimal Subtotal { get; set; }

    public Reserva Reserva { get; set; } = null!;
    public Alojamiento Alojamiento { get; set; } = null!;
}
