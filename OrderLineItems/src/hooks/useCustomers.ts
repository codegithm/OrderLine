import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { customersApi } from "@/lib/api/customers";
import { CreateCustomerRequest, CustomerSearchParams } from "@/types/api";

// Query keys
export const customersKeys = {
  all: ["customers"] as const,
  lists: () => [...customersKeys.all, "list"] as const,
  list: (params?: CustomerSearchParams) =>
    [...customersKeys.lists(), params] as const,
  details: () => [...customersKeys.all, "detail"] as const,
  detail: (id: string) => [...customersKeys.details(), id] as const,
};

// Hook to fetch paginated customers
export function useCustomers(params?: CustomerSearchParams) {
  return useQuery({
    queryKey: customersKeys.list(params),
    queryFn: () => customersApi.getCustomers(params),
    staleTime: 30000, // 30 seconds
    refetchOnWindowFocus: false,
  });
}

// Hook to fetch single customer
export function useCustomer(id: string, enabled = true) {
  return useQuery({
    queryKey: customersKeys.detail(id),
    queryFn: () => customersApi.getCustomer(id),
    enabled: !!id && enabled,
    staleTime: 60000, // 1 minute
  });
}

// Hook to create customer
export function useCreateCustomer() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: CreateCustomerRequest) =>
      customersApi.createCustomer(data),
    onSuccess: () => {
      // Invalidate customer lists to refetch
      queryClient.invalidateQueries({ queryKey: customersKeys.lists() });
    },
  });
}
