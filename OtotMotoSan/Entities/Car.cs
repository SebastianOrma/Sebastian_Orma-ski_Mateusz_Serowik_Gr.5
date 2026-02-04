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
        public List<string> AdditionalImages { get; set; } = new List<string>();
        
        // Nowe pola
        public string Transmission { get; set; } = "Manualna"; // Manualna / Automatyczna
        public double EngineCapacity { get; set; } // np. 2.0
        public int HorsePower { get; set; } // np. 150
        public string FuelType { get; set; } = "Benzyna"; // Benzyna, Diesel, LPG, Hybryda, Elektryk
        public bool IsDamaged { get; set; } // Czy uszkodzony

        public List<string> TechnicalData { get; set; } = new List<string>();
    }
}
