using AI.RulesEngine.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI.RulesEngine.Managers.Interfaces
{
    public interface IStorageManager
    {
        public Task<List<ProductEntity>> GetProductsAsync();
        public Task<List<ProductRulesEntity>> GetProductRulesAsync();
    }
}
