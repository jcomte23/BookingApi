using System.ComponentModel.DataAnnotations;

namespace BookingApi.DTOs;

public class RoomCreateDto
{
    [Required(ErrorMessage = "El nombre de la habitación es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "La descripción no puede exceder los 500 caracteres.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "La capacidad es obligatoria.")]
    [Range(1, 20, ErrorMessage = "La capacidad debe ser entre 1 y 20 personas.")]
    public int Capacity { get; set; }

    [Required(ErrorMessage = "El precio por noche es obligatorio.")]
    [Range(0, 10000, ErrorMessage = "El precio por noche debe ser mayor o igual a 0.")]
    public decimal PricePerNight { get; set; }

    public bool IsAvailable { get; set; } = true;
}
