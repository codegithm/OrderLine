import apiClient from "./client";
import {
  Customer,
  CreateCustomerRequest,
  CustomerSearchParams,
  PaginatedResponse,
} from "@/types/api";

const CUSTOMERS_ENDPOINT = "/api/customers";

export const customersApi = {
  // Get paginated list of customers with optional search
  async getCustomers(
    params?: CustomerSearchParams
  ): Promise<PaginatedResponse<Customer>> {
    const queryParams = new URLSearchParams();

    if (params?.search) {
      queryParams.append("search", params.search);
    }
    if (params?.page) {
      queryParams.append("page", params.page.toString());
    }
    if (params?.pageSize) {
      queryParams.append("pageSize", Math.min(params.pageSize, 100).toString());
    }

    const response = await apiClient.get<PaginatedResponse<Customer>>(
      `${CUSTOMERS_ENDPOINT}?${queryParams.toString()}`
    );
    return response.data;
  },

  // Get single customer by ID
  async getCustomer(id: string): Promise<Customer> {
    const response = await apiClient.get<Customer>(
      `${CUSTOMERS_ENDPOINT}/${id}`
    );
    return response.data;
  },

  // Create new customer
  async createCustomer(data: CreateCustomerRequest): Promise<Customer> {
    const response = await apiClient.post<Customer>(CUSTOMERS_ENDPOINT, data);
    return response.data;
  },
};
