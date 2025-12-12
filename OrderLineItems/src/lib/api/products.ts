import apiClient from "./client";
import { Product, PaginatedResponse } from "@/types/api";

const PRODUCTS_ENDPOINT = "/api/products";

export const productsApi = {
  // Get all products (paginated)
  async getProducts(
    page: number = 1,
    pageSize: number = 100
  ): Promise<PaginatedResponse<Product>> {
    const response = await apiClient.get<PaginatedResponse<Product>>(
      PRODUCTS_ENDPOINT,
      {
        params: { page, pageSize },
      }
    );
    return response.data;
  },

  // Get a specific product by ID
  async getProduct(id: string): Promise<Product> {
    const response = await apiClient.get<Product>(`${PRODUCTS_ENDPOINT}/${id}`);
    return response.data;
  },

  // Get product by SKU
  async getProductBySku(sku: string): Promise<Product> {
    const response = await apiClient.get<Product>(
      `${PRODUCTS_ENDPOINT}/sku/${sku}`
    );
    return response.data;
  },
};
