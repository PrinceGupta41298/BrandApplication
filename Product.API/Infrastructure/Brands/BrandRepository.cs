using System.Data;
using Dapper;
using Product.API.Domains;
using Product.API.Infrastructure.Data;

namespace Product.API.Infrastructure.Brands
{
    public class BrandRepository : IBrandRepository
    {
        private readonly IGenericRepository _genericRepository;

        public BrandRepository(IGenericRepository genericRepository)
        {
            _genericRepository = genericRepository;
        }

        public async Task<int> AddBrandAsync(BrandModel brandModel)
        {
            var dbPara = new DynamicParameters();

            dbPara.Add("@Name", brandModel.Name);
            dbPara.Add("@Description", brandModel.Description);
            dbPara.Add("@Logo_Url", brandModel.Logo_Url);

            return await _genericRepository.ExecuteAsync("uspBrandAdd",dbPara,commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteBrandAsync(BrandModel brandModel)
        {
            throw new NotImplementedException();
        }

        public async Task<BrandModel> GetBrandByIdAsync(BrandModel brandModel)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<BrandModel>> GetBrandListAsync()
        {
            return await _genericRepository.QueryAsync<BrandModel>("uspGetBrandList", null, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateBrandAsync(BrandModel brandModel)
        {
            throw new NotImplementedException();
        }
    }
}
