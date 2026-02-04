using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI.RulesEngine.Entities.Entities
{
    public class ProductEntity
    {
        public int ProductId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public int LicenseYear { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime ValidStartDate { get; set; }

        public DateTime? ValidEndDate { get; set; }   // optional in JSON

        public DateTime SalesStartDate { get; set; }

        public DateTime SalesEndDate { get; set; }

        public string FeeType { get; set; } = string.Empty;

        public decimal Amount { get; set; }
    }
}
