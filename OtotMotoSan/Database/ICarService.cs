using OtotMotoSan.DTOS;
using OtotMotoSan.Entities;

namespace OtotMotoSan.Database
{
    public interface ICarService
    {
        Task<List<BrandDto>> GetBrands();
        Task<List<Car>> GetCars();
        Task<Car?> GetCarById(int id);
        Task AddCar(Car car);
    }
}
