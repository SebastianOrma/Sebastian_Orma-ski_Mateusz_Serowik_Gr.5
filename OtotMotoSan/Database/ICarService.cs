using OtotMotoSan.DTOS;
using OtotMotoSan.Entities;

namespace OtotMotoSan.Database
{
    public interface ICarService
    {
        Task<List<BrandDto>> GetBrands();
    }
}
