import apiClient from "./client";
import { OrderStatusItem } from "@/types/api";

const STATUSES_ENDPOINT = "/api/statuses";

export const statusesApi = {
  // Get all order statuses
  async getStatuses(): Promise<OrderStatusItem[]> {
    const response = await apiClient.get<OrderStatusItem[]>(STATUSES_ENDPOINT);
    return response.data;
  },

  // Get a specific status by ID
  async getStatus(id: number): Promise<OrderStatusItem> {
    const response = await apiClient.get<OrderStatusItem>(
      `${STATUSES_ENDPOINT}/${id}`
    );
    return response.data;
  },
};
