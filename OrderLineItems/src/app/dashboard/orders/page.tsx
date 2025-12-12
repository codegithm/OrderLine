"use client";

import { useState, useEffect } from "react";
import Link from "next/link";
import { Plus, Search, Loader2, Eye } from "lucide-react";
import { useOrders, useCreateOrder } from "@/hooks/useOrders";
import { useCustomers } from "@/hooks/useCustomers";
import { useStatuses } from "@/hooks/useStatuses";
import { useCurrencies } from "@/hooks/useCurrencies";
import { useProducts } from "@/hooks/useProducts";
import {
  OrderStatus,
  CreateOrderRequest,
  CreateOrderLineItemRequest,
} from "@/types/api";

export default function OrdersPage() {
  const [searchStatus, setSearchStatus] = useState<OrderStatus | "">("");
  const [page, setPage] = useState(1);
  const [showCreateModal, setShowCreateModal] = useState(false);

  // Fetch statuses from database
  const { data: statusesData } = useStatuses();

  const { data, isLoading, error } = useOrders({
    status: searchStatus || undefined,
    page,
    pageSize: 10,
    sort: "-createdAt",
  });

  const statusColors: Record<string, string> = {
    Pending: "bg-yellow-100 text-yellow-800",
    Paid: "bg-green-100 text-green-800",
    Shipped: "bg-purple-100 text-purple-800",
    Fulfilled: "bg-blue-100 text-blue-800",
    Completed: "bg-blue-100 text-blue-800",
    Cancelled: "bg-red-100 text-red-800",
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Orders</h1>
          <p className="text-gray-600 mt-1">Manage your orders</p>
        </div>
        <button
          onClick={() => setShowCreateModal(true)}
          className="inline-flex items-center gap-2 px-4 py-2 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700 transition-colors"
        >
          <Plus className="h-5 w-5" />
          Create Order
        </button>
      </div>

      {/* Filters */}
      <div className="flex gap-4">
        <select
          value={searchStatus}
          onChange={(e) => {
            setSearchStatus(e.target.value as OrderStatus | "");
            setPage(1);
          }}
          className="px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500"
        >
          <option value="">All Statuses</option>
          {statusesData?.map((status) => (
            <option key={status.id} value={status.name}>
              {status.name}
            </option>
          ))}
        </select>
      </div>

      {/* Orders Table */}
      <div className="bg-white rounded-xl shadow-sm border border-gray-100 overflow-hidden">
        {isLoading ? (
          <div className="flex items-center justify-center py-12">
            <Loader2 className="h-8 w-8 animate-spin text-indigo-600" />
          </div>
        ) : error ? (
          <div className="p-6 text-center text-red-600">
            Failed to load orders. Please try again.
          </div>
        ) : data?.items?.length === 0 ? (
          <div className="p-12 text-center">
            <p className="text-gray-500">No orders found.</p>
            <button
              onClick={() => setShowCreateModal(true)}
              className="mt-4 text-indigo-600 hover:text-indigo-700"
            >
              Create your first order
            </button>
          </div>
        ) : (
          <>
            <table className="min-w-full divide-y divide-gray-200">
              <thead className="bg-gray-50">
                <tr>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Order ID
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Items
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Total
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Status
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Created
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Actions
                  </th>
                </tr>
              </thead>
              <tbody className="bg-white divide-y divide-gray-200">
                {data?.items?.map((order) => (
                  <tr key={order.id} className="hover:bg-gray-50">
                    <td className="px-6 py-4 whitespace-nowrap">
                      <div className="font-medium text-gray-900">
                        #{order.id.slice(0, 8)}
                      </div>
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-gray-600">
                      {order.lineItems?.length ?? 0} items
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-gray-900 font-medium">
                      {order.currencyCode}{" "}
                      {order.totalAmount.toLocaleString("en-ZA", {
                        minimumFractionDigits: 2,
                      })}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap">
                      <span
                        className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${
                          statusColors[order.status]
                        }`}
                      >
                        {order.status}
                      </span>
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-gray-600">
                      {new Date(order.createdAt).toLocaleDateString()}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap">
                      <Link
                        href={`/dashboard/orders/${order.id}`}
                        className="inline-flex items-center gap-1 text-indigo-600 hover:text-indigo-700"
                      >
                        <Eye className="h-4 w-4" />
                        View
                      </Link>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>

            {/* Pagination */}
            {data && data.totalPages > 1 && (
              <div className="px-6 py-4 border-t border-gray-100 flex items-center justify-between">
                <p className="text-sm text-gray-600">
                  Showing {(page - 1) * 10 + 1} to{" "}
                  {Math.min(page * 10, data.totalCount)} of {data.totalCount}{" "}
                  orders
                </p>
                <div className="flex gap-2">
                  <button
                    onClick={() => setPage((p) => Math.max(1, p - 1))}
                    disabled={!data.hasPreviousPage}
                    className="px-3 py-1 border rounded-md disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-50"
                  >
                    Previous
                  </button>
                  <button
                    onClick={() => setPage((p) => p + 1)}
                    disabled={!data.hasNextPage}
                    className="px-3 py-1 border rounded-md disabled:opacity-50 disabled:cursor-not-allowed hover:bg-gray-50"
                  >
                    Next
                  </button>
                </div>
              </div>
            )}
          </>
        )}
      </div>

      {/* Create Order Modal */}
      {showCreateModal && (
        <CreateOrderModal onClose={() => setShowCreateModal(false)} />
      )}
    </div>
  );
}

function CreateOrderModal({ onClose }: { onClose: () => void }) {
  const { data: customersData } = useCustomers({ pageSize: 100 });
  const { data: products, isLoading: productsLoading } = useProducts();
  const createOrder = useCreateOrder();

  const [formData, setFormData] = useState({
    customerId: "",
    currencyCode: "",
  });
  const [lineItems, setLineItems] = useState<CreateOrderLineItemRequest[]>([
    { productSku: "", quantity: 1, unitPrice: 0 },
  ]);
  const [errors, setErrors] = useState<Record<string, string>>({});

  // Get available currencies based on selected customer's country
  const selectedCustomer = customersData?.items?.find(
    (c) => c.id === formData.customerId
  );

  // Fetch currencies filtered by customer's country code
  const { data: currencies, isLoading: currenciesLoading } = useCurrencies(
    selectedCustomer?.countryCode
  );

  const addLineItem = () => {
    setLineItems([...lineItems, { productSku: "", quantity: 1, unitPrice: 0 }]);
  };

  const removeLineItem = (index: number) => {
    if (lineItems.length > 1) {
      setLineItems(lineItems.filter((_, i) => i !== index));
    }
  };

  const updateLineItem = (
    index: number,
    field: keyof CreateOrderLineItemRequest,
    value: string | number
  ) => {
    const updated = [...lineItems];
    if (field === "quantity" || field === "unitPrice") {
      updated[index][field] = Number(value);
    } else {
      updated[index][field] = value as string;
    }
    setLineItems(updated);
  };

  const calculateTotal = () => {
    return lineItems.reduce(
      (sum, item) => sum + item.quantity * item.unitPrice,
      0
    );
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setErrors({});

    // Validation
    const newErrors: Record<string, string> = {};
    if (!formData.customerId) {
      newErrors.customerId = "Customer is required";
    }
    if (!formData.currencyCode) {
      newErrors.currencyCode = "Currency is required";
    }

    const invalidItems = lineItems.some(
      (item) =>
        !item.productSku.trim() || item.quantity < 1 || item.unitPrice <= 0
    );
    if (invalidItems) {
      newErrors.lineItems =
        "All line items must have valid SKU, quantity (≥1), and price (>0)";
    }

    if (Object.keys(newErrors).length > 0) {
      setErrors(newErrors);
      return;
    }

    try {
      const request: CreateOrderRequest = {
        customerId: formData.customerId,
        currencyCode: formData.currencyCode,
        lineItems,
      };
      await createOrder.mutateAsync(request);
      onClose();
    } catch (error: unknown) {
      const apiError = error as {
        errors?: Record<string, string[]>;
        detail?: string;
      };
      if (apiError.errors) {
        const fieldErrors: Record<string, string> = {};
        for (const [key, value] of Object.entries(apiError.errors)) {
          fieldErrors[key.toLowerCase()] = value[0];
        }
        setErrors(fieldErrors);
      } else {
        setErrors({ submit: apiError.detail || "Failed to create order" });
      }
    }
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center overflow-y-auto p-4">
      <div className="fixed inset-0 bg-black/50" onClick={onClose} />
      <div className="relative bg-white rounded-xl shadow-xl w-full max-w-2xl mx-auto my-8 p-6 max-h-[90vh] overflow-y-auto">
        <h2 className="text-xl font-bold text-gray-900 mb-4">Create Order</h2>

        <form onSubmit={handleSubmit} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Customer
              </label>
              <select
                value={formData.customerId}
                onChange={(e) => {
                  setFormData({
                    ...formData,
                    customerId: e.target.value,
                    currencyCode: "",
                  });
                }}
                className={`w-full px-3 py-2 border rounded-lg focus:ring-2 focus:ring-indigo-500 ${
                  errors.customerId ? "border-red-500" : "border-gray-300"
                }`}
              >
                <option value="">Select customer</option>
                {customersData?.items?.map((customer) => (
                  <option key={customer.id} value={customer.id}>
                    {customer.name} ({customer.email})
                  </option>
                ))}
              </select>
              {errors.customerId && (
                <p className="text-red-500 text-sm mt-1">{errors.customerId}</p>
              )}
            </div>

            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Currency
              </label>
              <select
                value={formData.currencyCode}
                onChange={(e) =>
                  setFormData({ ...formData, currencyCode: e.target.value })
                }
                disabled={currenciesLoading || !formData.customerId}
                className={`w-full px-3 py-2 border rounded-lg focus:ring-2 focus:ring-indigo-500 ${
                  errors.currencyCode ? "border-red-500" : "border-gray-300"
                }`}
              >
                <option value="">
                  {currenciesLoading
                    ? "Loading currencies..."
                    : !formData.customerId
                    ? "Select a customer first"
                    : "Select currency"}
                </option>
                {currencies?.map((currency) => (
                  <option key={currency.code} value={currency.code}>
                    {currency.code} - {currency.name} ({currency.symbol})
                  </option>
                ))}
              </select>
              {errors.currencyCode && (
                <p className="text-red-500 text-sm mt-1">
                  {errors.currencyCode}
                </p>
              )}
            </div>
          </div>

          {/* Line Items */}
          <div>
            <div className="flex items-center justify-between mb-2">
              <label className="text-sm font-medium text-gray-700">
                Line Items
              </label>
              <button
                type="button"
                onClick={addLineItem}
                className="text-sm text-indigo-600 hover:text-indigo-700"
              >
                + Add Item
              </button>
            </div>

            {productsLoading ? (
              <div className="flex items-center justify-center py-4">
                <Loader2 className="h-5 w-5 animate-spin text-indigo-600" />
                <span className="ml-2 text-gray-600">Loading products...</span>
              </div>
            ) : (
              <div className="space-y-2">
                {lineItems.map((item, index) => {
                  const selectedProduct = products?.find(
                    (p) => p.sku === item.productSku
                  );
                  return (
                    <div key={index} className="flex gap-2 items-start">
                      <select
                        value={item.productSku}
                        onChange={(e) => {
                          const product = products?.find(
                            (p) => p.sku === e.target.value
                          );
                          updateLineItem(index, "productSku", e.target.value);
                          if (product) {
                            updateLineItem(
                              index,
                              "unitPrice",
                              product.unitPrice
                            );
                          }
                        }}
                        className="flex-1 px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500"
                      >
                        <option value="">Select product</option>
                        {products?.map((product) => (
                          <option key={product.sku} value={product.sku}>
                            {product.sku} - {product.name} (
                            {product.currencyCode}{" "}
                            {product.unitPrice.toFixed(2)})
                          </option>
                        ))}
                      </select>
                      <input
                        type="number"
                        placeholder="Qty"
                        min="1"
                        value={item.quantity}
                        onChange={(e) =>
                          updateLineItem(index, "quantity", e.target.value)
                        }
                        className="w-20 px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500"
                      />
                      <input
                        type="number"
                        placeholder="Price"
                        min="0.01"
                        step="0.01"
                        value={item.unitPrice || ""}
                        onChange={(e) =>
                          updateLineItem(index, "unitPrice", e.target.value)
                        }
                        className="w-28 px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500"
                      />
                      {lineItems.length > 1 && (
                        <button
                          type="button"
                          onClick={() => removeLineItem(index)}
                          className="px-3 py-2 text-red-600 hover:bg-red-50 rounded-lg"
                        >
                          ×
                        </button>
                      )}
                    </div>
                  );
                })}
              </div>
            )}
            {errors.lineItems && (
              <p className="text-red-500 text-sm mt-1">{errors.lineItems}</p>
            )}
          </div>

          {/* Total */}
          <div className="bg-gray-50 p-4 rounded-lg">
            <div className="flex justify-between text-lg font-semibold">
              <span>Total:</span>
              <span>
                {formData.currencyCode || "ZAR"}{" "}
                {calculateTotal().toLocaleString("en-ZA", {
                  minimumFractionDigits: 2,
                })}
              </span>
            </div>
          </div>

          {errors.submit && (
            <p className="text-red-500 text-sm">{errors.submit}</p>
          )}

          <div className="flex gap-3 pt-4">
            <button
              type="button"
              onClick={onClose}
              className="flex-1 px-4 py-2 border border-gray-300 rounded-lg hover:bg-gray-50 transition-colors"
            >
              Cancel
            </button>
            <button
              type="submit"
              disabled={createOrder.isPending}
              className="flex-1 px-4 py-2 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700 disabled:opacity-50 transition-colors inline-flex items-center justify-center gap-2"
            >
              {createOrder.isPending && (
                <Loader2 className="h-4 w-4 animate-spin" />
              )}
              Create Order
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
