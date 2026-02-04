/**
 * Product Data Transfer Object
 * Represents a product in the system
 */
export interface ProductDTO {
  productId: number;
  name: string;
  code: string;
  licenseYear: number;
  description: string;
  validStartDate: string; // ISO 8601 date string
  validEndDate: string | null; // Optional, ISO 8601 date string
  salesStartDate: string; // ISO 8601 date string
  salesEndDate: string; // ISO 8601 date string
  feeType: string;
  amount: number; // decimal in C# maps to number
}


