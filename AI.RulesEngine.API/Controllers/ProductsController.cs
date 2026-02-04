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
        public IActionResult GetProducts()
        {
            var products = _storageManager.GetProducts();

            List<ProductDto> productsDto = _mapper.Map<List<ProductDto>>(products);

            return Ok(productsDto);
        }

        [HttpGet("Rules")]
        public IActionResult GetProductRules()
        {
            var productRules = _storageManager.GetProductRules();

            List<ProductRulesDto> productRulesDto = _mapper.Map<List<ProductRulesDto>>(productRules);
            return Ok(productRulesDto);
        }
    }
}
