using AI.RulesEngine.Managers.Interfaces;
using AI.RulesEngine.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI.RulesEngine.Managers.Implementation
{
    public class StorageManager : IStorageManager
    {
        private readonly IStorageRepository _storageRepository;

        public StorageManager(IStorageRepository storageRepository)
        {
            _storageRepository = storageRepository ?? throw new ArgumentNullException(nameof(storageRepository));
        }

        public List<Entities.Entities.ProductEntity> GetProducts()
        {
            return _storageRepository.GetProducts();
        }
    }
}
