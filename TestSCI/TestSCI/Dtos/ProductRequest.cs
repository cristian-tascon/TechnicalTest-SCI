using System.ComponentModel.DataAnnotations;

namespace TestSCI.Dtos
{
    public sealed class ProductRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Name { get; init; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; init; }

        [Range(0.0, 9999999999999.99)]
        public decimal Price { get; init; }
    }
}
