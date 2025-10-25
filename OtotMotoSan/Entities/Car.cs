namespace OtotMotoSan.Entities
{
    public class Car
    {
        public int Id { get; set; }
        public int BrandId { get; set; }
        public string Model { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Price { get; set; }
        public string Color { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public List<string> TechnicalData { get; set; } = new List<string>();
    }
}
