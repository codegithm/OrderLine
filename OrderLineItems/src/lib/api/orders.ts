import apiClient, { withIdempotencyKey } from "./client";
import {
  Order,
  CreateOrderRequest,
  UpdateOrderStatusRequest,
  OrderSearchParams,
  PaginatedResponse,
  CreateOrderLineItemRequest,
  OrderLineItem,
} from "@/types/api";

const ORDERS_ENDPOINT = "/api/orders";

export const ordersApi = {
  // Get paginated list of orders with optional filters
  async getOrders(
    params?: OrderSearchParams
  ): Promise<PaginatedResponse<Order>> {
    const queryParams = new URLSearchParams();

    if (params?.customerId) {
      queryParams.append("customerId", params.customerId);
    }
    if (params?.status) {
      queryParams.append("status", params.status);
    }
    if (params?.page) {
      queryParams.append("page", params.page.toString());
    }
    if (params?.pageSize) {
      queryParams.append("pageSize", Math.min(params.pageSize, 100).toString());
    }
    if (params?.sort) {
      queryParams.append("sort", params.sort);
    }

    const response = await apiClient.get<PaginatedResponse<Order>>(
      `${ORDERS_ENDPOINT}?${queryParams.toString()}`
    );
    return response.data;
  },

  // Get single order by ID (includes line items)
  async getOrder(id: string): Promise<Order> {
    const response = await apiClient.get<Order>(`${ORDERS_ENDPOINT}/${id}`);
    return response.data;
  },

  // Create new order
  async createOrder(data: CreateOrderRequest): Promise<Order> {
    const response = await apiClient.post<Order>(ORDERS_ENDPOINT, data);
    return response.data;
  },

  // Update order status (idempotent)
  async updateOrderStatus(
    id: string,
    data: UpdateOrderStatusRequest,
    idempotencyKey?: string
  ): Promise<Order> {
    const headers = idempotencyKey
      ? { "Idempotency-Key": idempotencyKey }
      : withIdempotencyKey();

    const response = await apiClient.put<Order>(
      `${ORDERS_ENDPOINT}/${id}/status`,
      data,
      { headers }
    );
    return response.data;
  },

  // Add line items to an existing order
  async addLineItems(
    orderId: string,
    lineItems: CreateOrderLineItemRequest[]
  ): Promise<OrderLineItem[]> {
    const response = await apiClient.post<OrderLineItem[]>(
      `${ORDERS_ENDPOINT}/${orderId}/lineitems`,
      lineItems
    );
    return response.data;
  },
};
