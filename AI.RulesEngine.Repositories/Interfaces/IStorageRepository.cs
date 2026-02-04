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
        public List<ProductEntity> GetProducts();

        public List<ProductRulesEntity> GetProductRules();

    }
}
