using System.ComponentModel.DataAnnotations;

namespace BookingApi.DTOs;

public class RoomCreateDto
{
    [Required(ErrorMessage = "The room name is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "The name must be between 3 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "The description cannot exceed 500 characters.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "The capacity is required.")]
    [Range(1, 20, ErrorMessage = "The capacity must be between 1 and 20 people.")]
    public int Capacity { get; set; }

    [Required(ErrorMessage = "The price per night is required.")]
    [Range(0, 10000, ErrorMessage = "The price per night must be greater than or equal to 0.")]
    public decimal PricePerNight { get; set; }

    public bool IsAvailable { get; set; } = true;
}
