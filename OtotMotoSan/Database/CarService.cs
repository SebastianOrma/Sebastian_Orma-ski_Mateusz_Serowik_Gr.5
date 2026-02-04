using OtotMotoSan.DTOS;
using OtotMotoSan.Entities;
using OtotMotoSan.Mappers;

namespace OtotMotoSan.Database
{
    public class CarService : ICarService
    {
        private const string DbPath = "db.json";
        private List<Brand>? _dbBrands;

        // Metoda która w prawdziwej aplikacji będzie pobierała listę wszystkich marek z 
        // bazy danych
        // U nas udaje, że pobiera
        public async Task<List<BrandDto>> GetBrands()
        {
            _dbBrands = CreateAllBrands();
            if (_dbBrands is not null)
            {
                await Task.Delay(100); // Small delay simulation
                return _dbBrands!.Select(b => b.ToBrandDto()).ToList();
            }
            else
                return new List<BrandDto>();
        }

        public async Task<List<Car>> GetCars()
        {
            if (!File.Exists(DbPath))
            {
                return new List<Car>();
            }

            var json = await File.ReadAllTextAsync(DbPath);
            var cars = System.Text.Json.JsonSerializer.Deserialize<List<Car>>(json);
            return cars ?? new List<Car>();
        }

        public async Task<Car?> GetCarById(int id)
        {
            var cars = await GetCars();
            return cars.FirstOrDefault(c => c.Id == id);
        }

        public async Task AddCar(Car car)
        {
            var cars = await GetCars();
            
            // Simple ID generation
            car.Id = cars.Any() ? cars.Max(c => c.Id) + 1 : 1;
            
            cars.Add(car);
            
            var json = System.Text.Json.JsonSerializer.Serialize(cars, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(DbPath, json);
        }

        // Symulacja
        private List<Brand>? CreateAllBrands()
        {
            return new List<Brand>
            {
                new Brand { Id = 1, Name = "Mercedes"},
                new Brand { Id = 2, Name = "BMW"},
                new Brand { Id = 3, Name = "Audi"},
                new Brand { Id = 4, Name = "Skoda"},
                new Brand { Id = 5, Name = "Renault"},
                new Brand { Id = 6, Name = "Ford"},
                new Brand { Id = 7, Name = "Fiat"},
                new Brand { Id = 8, Name = "Alfa Romeo"},
            };
        }

    }
}
