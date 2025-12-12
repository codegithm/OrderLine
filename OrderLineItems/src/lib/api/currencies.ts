import apiClient from "./client";
import { Currency } from "@/types/api";

const CURRENCIES_ENDPOINT = "/api/currencies";

export const currenciesApi = {
  // Get all currencies (optionally filtered by country code)
  async getCurrencies(countryCode?: string): Promise<Currency[]> {
    const params = countryCode ? { countryCode } : {};
    const response = await apiClient.get<Currency[]>(CURRENCIES_ENDPOINT, {
      params,
    });
    return response.data;
  },

  // Get a specific currency by code
  async getCurrency(code: string): Promise<Currency> {
    const response = await apiClient.get<Currency>(
      `${CURRENCIES_ENDPOINT}/${code}`
    );
    return response.data;
  },
};
