'use client';

import { productsService } from '@/services/ProductsService';

export default function Home() {
  const handleGetProducts = async () => {
    try {
      await productsService.getProducts();
      console.log('Products fetched successfully');
    } catch (error) {
      console.error('Failed to fetch products:', error);
    }
  };

  return (
    <div className="flex min-h-screen items-center justify-center p-8">
      <button
        onClick={handleGetProducts}
        className="px-6 py-3 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition-colors"
      >
        Get Products
      </button>
    </div>
  );
}
