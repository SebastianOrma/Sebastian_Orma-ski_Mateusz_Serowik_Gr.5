using OtotMotoSan.DTOS;
using OtotMotoSan.Entities;
using OtotMotoSan.Mappers;

namespace OtotMotoSan.Database
{
    public class CarService : ICarService
    {
        List<Brand>? _dbBrands;
        List<Car>? _dbCars;


        // Metoda która w prawdziwej aplikacji będzie pobnierała listę wszystkich marek z 
        // bazy danych
        // U nas udaje, że pobiera
        public async Task<List<BrandDto>> GetBrands()
        {
            _dbBrands = CreateAllBrands();
            if (_dbBrands is not null)
            {
                await Task.Delay(1000);
                return _dbBrands!.Select(b => b.ToBrandDto()).ToList();
            }
            else
                return new List<BrandDto>();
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
