using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AI.RulesEngine.Entities.Entities
{
    public class ProductRulesEntity
    {
        // --- Product fields (appear on every row in your sample) ---
        public int ProductId { get; set; }
        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;
        public int LicenseYear { get; set; }

        // Your JSON uses "description" (lowercase)
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        public DateTime ValidStartDate { get; set; }
        public DateTime? ValidEndDate { get; set; }

        public DateTime SalesStartDate { get; set; }
        public DateTime SalesEndDate { get; set; }

        public string FeeType { get; set; } = default!;
        public decimal Amount { get; set; }

        // --- Policy / rule fields ---
        public int PolicyId { get; set; }
        public string PolicyName { get; set; } = default!;
        public bool IsActive { get; set; }

        // Rule “shape” varies by policy
        public string? Condition { get; set; }

        // Common “value” style fields (age, max qty, etc.)
        public string? Value { get; set; }

        // Appears on age-based rules
        public string? AgeAsOF { get; set; }

        // Appears on residency rules
        public string? Residency { get; set; }

        // Appears on cross-sell / auto-include / up-sell rules
        public int? CrossSellAutoIncludeProductId { get; set; }
        public string? ProductCode { get; set; }
        public bool? IgnoreValidFromDate { get; set; }
        public bool? IgnoreValidToDate { get; set; }
        public int? Quantity { get; set; }
    }
}
