import { useQuery } from "@tanstack/react-query";
import { productsApi } from "@/lib/api/products";
import { Product, PaginatedResponse } from "@/types/api";

// Query keys for products
export const productsKeys = {
  all: ["products"] as const,
  lists: () => [...productsKeys.all, "list"] as const,
  list: () => [...productsKeys.lists()] as const,
  details: () => [...productsKeys.all, "detail"] as const,
  detail: (id: string) => [...productsKeys.details(), id] as const,
  detailBySku: (sku: string) =>
    [...productsKeys.details(), "sku", sku] as const,
};

// Fetch all products (returns items array from paginated response)
export function useProducts() {
  return useQuery<Product[], Error>({
    queryKey: productsKeys.list(),
    queryFn: async () => {
      const response = await productsApi.getProducts(1, 100);
      return response.items;
    },
    staleTime: 1000 * 60 * 5, // Cache for 5 minutes
  });
}

// Fetch single product by ID
export function useProduct(id: string) {
  return useQuery<Product, Error>({
    queryKey: productsKeys.detail(id),
    queryFn: () => productsApi.getProduct(id),
    enabled: !!id,
    staleTime: 1000 * 60 * 5,
  });
}

// Fetch product by SKU
export function useProductBySku(sku: string) {
  return useQuery<Product, Error>({
    queryKey: productsKeys.detailBySku(sku),
    queryFn: () => productsApi.getProductBySku(sku),
    enabled: !!sku,
    staleTime: 1000 * 60 * 5,
  });
}
