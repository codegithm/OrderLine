import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { ordersApi } from "@/lib/api/orders";
import {
  CreateOrderRequest,
  UpdateOrderStatusRequest,
  OrderSearchParams,
  OrderStatus,
  CreateOrderLineItemRequest,
} from "@/types/api";

// Query keys
export const ordersKeys = {
  all: ["orders"] as const,
  lists: () => [...ordersKeys.all, "list"] as const,
  list: (params?: OrderSearchParams) =>
    [...ordersKeys.lists(), params] as const,
  details: () => [...ordersKeys.all, "detail"] as const,
  detail: (id: string) => [...ordersKeys.details(), id] as const,
};

// Hook to fetch paginated orders
export function useOrders(params?: OrderSearchParams) {
  return useQuery({
    queryKey: ordersKeys.list(params),
    queryFn: () => ordersApi.getOrders(params),
    staleTime: 15000, // 15 seconds - orders change more frequently
    refetchOnWindowFocus: false,
  });
}

// Hook to fetch single order with line items
export function useOrder(id: string, enabled = true) {
  return useQuery({
    queryKey: ordersKeys.detail(id),
    queryFn: () => ordersApi.getOrder(id),
    enabled: !!id && enabled,
    staleTime: 30000, // 30 seconds
  });
}

// Hook to create order
export function useCreateOrder() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: CreateOrderRequest) => ordersApi.createOrder(data),
    onSuccess: (order) => {
      // Invalidate order lists to refetch
      queryClient.invalidateQueries({ queryKey: ordersKeys.lists() });
      // Pre-populate the cache with the new order
      queryClient.setQueryData(ordersKeys.detail(order.id), order);
    },
  });
}

// Hook to update order status
export function useUpdateOrderStatus() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, status }: { id: string; status: OrderStatus }) =>
      ordersApi.updateOrderStatus(id, { status }),
    onSuccess: (updatedOrder) => {
      // Update the order in cache
      queryClient.setQueryData(
        ordersKeys.detail(updatedOrder.id),
        updatedOrder
      );
      // Invalidate order lists to refetch
      queryClient.invalidateQueries({ queryKey: ordersKeys.lists() });
    },
    onMutate: async ({ id, status }) => {
      // Cancel any outgoing refetches
      await queryClient.cancelQueries({ queryKey: ordersKeys.detail(id) });

      // Snapshot the previous value
      const previousOrder = queryClient.getQueryData(ordersKeys.detail(id));

      // Optimistically update to the new value
      queryClient.setQueryData(
        ordersKeys.detail(id),
        (old: typeof previousOrder) => (old ? { ...old, status } : old)
      );

      // Return a context object with the snapshotted value
      return { previousOrder };
    },
    onError: (_err, { id }, context) => {
      // Rollback on error
      if (context?.previousOrder) {
        queryClient.setQueryData(ordersKeys.detail(id), context.previousOrder);
      }
    },
  });
}

// Hook to add line items to an existing order
export function useAddLineItems() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      orderId,
      lineItems,
    }: {
      orderId: string;
      lineItems: CreateOrderLineItemRequest[];
    }) => ordersApi.addLineItems(orderId, lineItems),
    onSuccess: (_newLineItems, { orderId }) => {
      // Invalidate the specific order to refetch with new line items
      queryClient.invalidateQueries({ queryKey: ordersKeys.detail(orderId) });
      // Invalidate order lists as totals may have changed
      queryClient.invalidateQueries({ queryKey: ordersKeys.lists() });
    },
  });
}
