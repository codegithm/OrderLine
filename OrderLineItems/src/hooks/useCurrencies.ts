import { useQuery } from "@tanstack/react-query";
import { currenciesApi } from "@/lib/api/currencies";
import { Currency } from "@/types/api";

// Query keys for currencies
export const currenciesKeys = {
  all: ["currencies"] as const,
  lists: () => [...currenciesKeys.all, "list"] as const,
  list: (countryCode?: string) =>
    countryCode
      ? ([...currenciesKeys.lists(), { countryCode }] as const)
      : ([...currenciesKeys.lists()] as const),
  details: () => [...currenciesKeys.all, "detail"] as const,
  detail: (code: string) => [...currenciesKeys.details(), code] as const,
};

// Fetch all currencies (optionally filtered by country code)
export function useCurrencies(countryCode?: string) {
  return useQuery<Currency[], Error>({
    queryKey: currenciesKeys.list(countryCode),
    queryFn: () => currenciesApi.getCurrencies(countryCode),
    staleTime: 1000 * 60 * 30, // Currencies are very static, cache for 30 minutes
  });
}

// Fetch single currency by code
export function useCurrency(code: string) {
  return useQuery<Currency, Error>({
    queryKey: currenciesKeys.detail(code),
    queryFn: () => currenciesApi.getCurrency(code),
    enabled: !!code,
    staleTime: 1000 * 60 * 30,
  });
}
