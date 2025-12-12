// Customer types
export interface Customer {
  id: string;
  name: string;
  email: string;
  countryCode: string;
  createdAt: string;
}

export interface CreateCustomerRequest {
  name: string;
  email: string;
  countryCode: string;
}

// Order Status (from database)
export interface OrderStatusItem {
  id: number;
  name: string;
  description?: string;
  displayOrder: number;
}

// Order types
export type OrderStatus =
  | "Pending"
  | "Paid"
  | "Fulfilled"
  | "Cancelled"
  | "Shipped";

export interface OrderLineItem {
  id: string;
  orderId: string;
  productSku: string;
  quantity: number;
  unitPrice: number;
}

export interface Order {
  id: string;
  customerId: string;
  customer?: Customer;
  status: OrderStatus;
  createdAt: string;
  currencyCode: string;
  totalAmount: number;
  lineItems: OrderLineItem[];
}

export interface CreateOrderLineItemRequest {
  productSku: string;
  quantity: number;
  unitPrice: number;
}

export interface CreateOrderRequest {
  customerId: string;
  currencyCode: string;
  lineItems: CreateOrderLineItemRequest[];
}

export interface UpdateOrderStatusRequest {
  status: OrderStatus;
}

// Product types (from database)
export interface Product {
  id: string;
  sku: string;
  name: string;
  description?: string;
  unitPrice: number;
  currencyCode: string;
}

// Currency types (from database)
export interface Currency {
  id: number;
  code: string;
  name: string;
  symbol: string;
  countryCode: string;
  countryName: string;
}

// Pagination types
export interface PaginatedResponse<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface PaginationParams {
  page?: number;
  pageSize?: number;
}

export interface CustomerSearchParams extends PaginationParams {
  search?: string;
}

export interface OrderSearchParams extends PaginationParams {
  customerId?: string;
  status?: OrderStatus;
  sort?: "createdAt" | "totalAmount" | "-createdAt" | "-totalAmount";
}

export interface ProductSearchParams extends PaginationParams {
  search?: string;
}

// Error types
export interface ApiError {
  type?: string;
  title: string;
  status: number;
  detail?: string;
  instance?: string;
  errors?: Record<string, string[]>;
}

// SADC countries and currencies (fallback/reference - actual data from DB)
export const SADC_COUNTRIES: Record<
  string,
  { name: string; currencies: string[] }
> = {
  AO: { name: "Angola", currencies: ["AOA"] },
  BW: { name: "Botswana", currencies: ["BWP"] },
  KM: { name: "Comoros", currencies: ["KMF"] },
  CD: { name: "DRC", currencies: ["CDF"] },
  SZ: { name: "Eswatini", currencies: ["SZL", "ZAR"] },
  LS: { name: "Lesotho", currencies: ["LSL", "ZAR"] },
  MG: { name: "Madagascar", currencies: ["MGA"] },
  MW: { name: "Malawi", currencies: ["MWK"] },
  MU: { name: "Mauritius", currencies: ["MUR"] },
  MZ: { name: "Mozambique", currencies: ["MZN"] },
  NA: { name: "Namibia", currencies: ["NAD", "ZAR"] },
  SC: { name: "Seychelles", currencies: ["SCR"] },
  ZA: { name: "South Africa", currencies: ["ZAR"] },
  TZ: { name: "Tanzania", currencies: ["TZS"] },
  ZM: { name: "Zambia", currencies: ["ZMW"] },
  ZW: { name: "Zimbabwe", currencies: ["ZWL", "USD"] },
};

export const SADC_CURRENCIES: Record<string, string> = {
  AOA: "Angolan Kwanza",
  BWP: "Botswana Pula",
  KMF: "Comorian Franc",
  CDF: "Congolese Franc",
  SZL: "Swazi Lilangeni",
  LSL: "Lesotho Loti",
  MGA: "Malagasy Ariary",
  MWK: "Malawian Kwacha",
  MUR: "Mauritian Rupee",
  MZN: "Mozambican Metical",
  NAD: "Namibian Dollar",
  SCR: "Seychellois Rupee",
  ZAR: "South African Rand",
  TZS: "Tanzanian Shilling",
  ZMW: "Zambian Kwacha",
  ZWL: "Zimbabwean Dollar",
  USD: "US Dollar",
};

// Common Monetary Area (CMA) currencies
export const CMA_CURRENCIES = ["ZAR", "NAD", "LSL", "SZL"];

export function getCurrenciesForCountry(countryCode: string): string[] {
  return SADC_COUNTRIES[countryCode]?.currencies || [];
}

export function isValidSADCCountry(countryCode: string): boolean {
  return countryCode in SADC_COUNTRIES;
}

export function isValidCurrencyForCountry(
  countryCode: string,
  currencyCode: string
): boolean {
  const validCurrencies = getCurrenciesForCountry(countryCode);
  return validCurrencies.includes(currencyCode);
}
