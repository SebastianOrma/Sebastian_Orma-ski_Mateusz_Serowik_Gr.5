using OtotMotoSan.DTOS;
using OtotMotoSan.Entities;

namespace OtotMotoSan.Mappers
{
    public static class Mapper
    {
        public static BrandDto ToBrandDto (this Brand dto)
        {
            return new BrandDto
            {
                Id = dto.Id,
                Name = dto.Name,
            };
        }

        public static CarCardDto ToCarCardDto(this Car dto, List<BrandDto> brands)
        {
            return new CarCardDto
            {
                Id = dto.Id,
                Model = dto.Model,
                DisplayPrice = $"{dto.Price.ToString("#0.00")} PLN",
                Image = dto.Image,
                Brand = brands.First(b => b.Id == dto.BrandId).Name
            };
        }
    }
}


