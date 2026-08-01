using Product.API.Domains;

namespace Product.API.Infrastructure.Brands
{
    public interface IBrandRepository
    {
        Task<IEnumerable<BrandModel>> GetBrandListAsync();

        Task<BrandModel> GetBrandByIdAsync(BrandModel brandModel);

        Task<int> AddBrandAsync(BrandModel brandModel);

        Task<int> UpdateBrandAsync(BrandModel brandModel);

        Task<int> DeleteBrandAsync(BrandModel brandModel);
    }
}
