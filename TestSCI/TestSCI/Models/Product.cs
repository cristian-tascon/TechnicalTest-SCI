namespace TestSCI.Models
{
    public sealed class Product
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public decimal Price { get; init; }
        public DateTime CreatedDate { get; init; }
    }
}
