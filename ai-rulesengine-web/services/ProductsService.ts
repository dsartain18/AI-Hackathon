import { ProductDTO, ProductRulesDTO } from '@/dto';



export interface ProductsApiResponse<T> {
  data: T;
  success: boolean;
  message?: string;
}

interface AppConfig {
  apiUrl: string;
}

class ProductsService {
  private baseUrl: string | null = null;
  private configPromise: Promise<void> | null = null;

  constructor() {
    // Configuration will be loaded on first use
  }

  /**
   * Load configuration from config.json
   * Tries config.local.json first (for local dev), falls back to config.json
   */
  private async loadConfig(): Promise<void> {
    if (this.baseUrl !== null) {
      return; // Already loaded
    }

    if (this.configPromise) {
      return this.configPromise; // Already loading
    }

    this.configPromise = (async () => {
      try {
        // Try local config first
        const localResponse = await fetch('/config.local.json');
        if (localResponse.ok) {
          const config: AppConfig = await localResponse.json();
          this.baseUrl = config.apiUrl;
          return;
        }
      } catch (error) {
        // Local config doesn't exist, try main config
      }

      // Fallback to main config
      const response = await fetch('/config.json');
      if (!response.ok) {
        throw new Error('Failed to load configuration');
      }
      const config: AppConfig = await response.json();
      this.baseUrl = config.apiUrl;
    })();

    return this.configPromise;
  }

  /**
   * Fetch all products
   */
  async getProducts(): Promise<ProductDTO[]> {
    await this.loadConfig();
    
    try {
      const response = await fetch(`${this.baseUrl}/api/Products/Get`, {
        method: 'GET',
        headers: {
          'Content-Type': 'application/json',
        },
      });

      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      const result: ProductsApiResponse<ProductDTO[]> = await response.json();
      return result.data;
    } catch (error) {
      console.error('Error fetching products:', error);
      throw error;
    }
  }

  /**
   * Fetch a single product by ID
   */
  async getProductById(id: string): Promise<ProductDTO> {
    await this.loadConfig();
    
    try {
      const response = await fetch(`${this.baseUrl}/api/Products/${id}`, {
        method: 'GET',
        headers: {
          'Content-Type': 'application/json',
        },
      });

      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      const result: ProductsApiResponse<ProductDTO> = await response.json();
      return result.data;
    } catch (error) {
      console.error(`Error fetching product ${id}:`, error);
      throw error;
    }
  }

  /**
   * Fetch all product rules
   */
  async getProductRules(): Promise<ProductRulesDTO[]> {
    await this.loadConfig();
    
    try {
      const response = await fetch(`${this.baseUrl}/api/Products/Rules`, {
        method: 'GET',
        headers: {
          'Content-Type': 'application/json',
        },
      });

      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      const result: ProductsApiResponse<ProductRulesDTO[]> = await response.json();
      return result.data;
    } catch (error) {
      console.error('Error fetching product rules:', error);
      throw error;
    }
  }
}

// Export a singleton instance
export const productsService = new ProductsService();

export default ProductsService;
