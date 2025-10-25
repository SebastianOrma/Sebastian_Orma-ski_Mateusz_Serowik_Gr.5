namespace OtotMotoSan.DTOS
{
    public class CarCardDto
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string DisplayPrice { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
    }
}
