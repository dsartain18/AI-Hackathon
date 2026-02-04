using AI.RulesEngine.Dto;
using AI.RulesEngine.Managers.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AI.RulesEngine.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IStorageManager _storageManager;
        private readonly IMapper _mapper;

        public ProductsController(IStorageManager storageManager, IMapper mapper)
        {
            _storageManager = storageManager ?? throw new ArgumentNullException(nameof(storageManager));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));    
        }

        [HttpGet("Get")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _storageManager.GetProductsAsync();

            List<ProductDto> productsDto = _mapper.Map<List<ProductDto>>(products);

            return Ok(productsDto);
        }

        [HttpGet("Rules")]
        public async Task<IActionResult> GetProductRules()
        {
            var productRules = await _storageManager.GetProductRulesAsync();

            List<ProductRulesDto> productRulesDto = _mapper.Map<List<ProductRulesDto>>(productRules);
            return Ok(productRulesDto);
        }
    }
}
