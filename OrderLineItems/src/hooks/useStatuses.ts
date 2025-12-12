import { useQuery } from "@tanstack/react-query";
import { statusesApi } from "@/lib/api/statuses";
import { OrderStatusItem } from "@/types/api";

// Query keys for statuses
export const statusesKeys = {
  all: ["statuses"] as const,
  lists: () => [...statusesKeys.all, "list"] as const,
  list: () => [...statusesKeys.lists()] as const,
  details: () => [...statusesKeys.all, "detail"] as const,
  detail: (id: number) => [...statusesKeys.details(), id] as const,
};

// Fetch all statuses
export function useStatuses() {
  return useQuery<OrderStatusItem[], Error>({
    queryKey: statusesKeys.list(),
    queryFn: () => statusesApi.getStatuses(),
    staleTime: 1000 * 60 * 10, // Statuses are relatively static, cache for 10 minutes
  });
}

// Fetch single status by ID
export function useStatus(id: number) {
  return useQuery<OrderStatusItem, Error>({
    queryKey: statusesKeys.detail(id),
    queryFn: () => statusesApi.getStatus(id),
    enabled: !!id,
    staleTime: 1000 * 60 * 10,
  });
}
