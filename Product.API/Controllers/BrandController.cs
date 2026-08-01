using System.Numerics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Product.API.Application;
using Product.API.Domains;
using Product.API.Infrastructure.Brands;

namespace Product.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : ControllerBase
    {
        private readonly IBrandRepository _repository;
        private ApiResponseModel _response;

        public BrandController(IBrandRepository repository)
        {
            _repository = repository;
            _response = new ApiResponseModel();
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var brands = await _repository.GetBrandListAsync();

                _response.IsSuccess = true;
                _response.Result = brands;
                _response.ErrorCode = "00";
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Errors = new List<string> { ex.Message };
                _response.ErrorCode = "01";
            }

            return Ok(_response);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] BrandRequestModel reqinfo)
        {
            try
            {
                if(reqinfo != null)
                {
                    var reqinfoModel = new BrandModel
                    {
                        Name = reqinfo.Name,
                        Description = reqinfo.Description,
                        Logo_Url = reqinfo.Logo_Url
                    };
                   int totalRowAffected = await _repository.AddBrandAsync(reqinfoModel);
                    if(totalRowAffected> 0)
                    {
                        _response.IsSuccess = true;
                        _response.ErrorCode = "00";
                        _response.Errors = new List<string> { "Brand added successfully" };
                    }
                    else
                    {
                        _response.IsSuccess = true;
                        _response.ErrorCode = "01";
                        _response.Errors = new List<string> { "Brand not  added successfully" };
                    }

                   

                   
                }
                else
                {
                    _response.IsSuccess = true;
                    _response.ErrorCode = "01";
                    _response.Errors = new List<string> { "Request Model is null or empty" };
                }


            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Errors = new List<string> { ex.Message };
                _response.ErrorCode = "01";

                return BadRequest(_response);
            }
            return Ok(_response);
        }
    }
}
