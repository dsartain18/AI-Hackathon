/**
 * Product Rules Data Transfer Object
 * Represents rules and configurations applied to products
 * Combines product information with policy/rule details
 */
export interface ProductRulesDTO {
  // --- Product fields ---
  productId: number;
  name: string;
  code: string;
  licenseYear: number;
  description: string | null;
  validStartDate: string; // ISO 8601 date string
  validEndDate: string | null; // Optional, ISO 8601 date string
  salesStartDate: string; // ISO 8601 date string
  salesEndDate: string; // ISO 8601 date string
  feeType: string;
  amount: number; // decimal in C# maps to number

  // --- Policy / rule fields ---
  policyId: number;
  policyName: string;
  isActive: boolean;

  // Rule "shape" varies by policy
  condition: string | null;

  // Common "value" style fields (age, max qty, etc.)
  value: string | null;

  // Appears on age-based rules
  ageAsOF: string | null;

  // Appears on residency rules
  residency: string | null;

  // Appears on cross-sell / auto-include / up-sell rules
  crossSellAutoIncludeProductId: number | null;
  productCode: string | null;
  ignoreValidFromDate: boolean | null;
  ignoreValidToDate: boolean | null;
  quantity: number | null;
}

