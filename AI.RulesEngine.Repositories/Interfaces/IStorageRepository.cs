using AI.RulesEngine.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI.RulesEngine.Repositories.Interfaces
{
    public interface IStorageRepository
    {
        public Task<List<ProductEntity>> GetProductsAsync();

        public Task<List<ProductRulesEntity>> GetProductRulesAsync();

    }
}
