"use client";

import { useState } from "react";
import { useParams, useRouter } from "next/navigation";
import { ArrowLeft, Loader2, Plus } from "lucide-react";
import {
  useOrder,
  useUpdateOrderStatus,
  useAddLineItems,
} from "@/hooks/useOrders";
import { useStatuses } from "@/hooks/useStatuses";
import { useProducts } from "@/hooks/useProducts";
import { useCurrency } from "@/hooks/useCurrencies";
import { OrderStatus, CreateOrderLineItemRequest } from "@/types/api";

export default function OrderDetailPage() {
  const params = useParams();
  const router = useRouter();
  const orderId = params.id as string;
  const [showAddLineItems, setShowAddLineItems] = useState(false);

  const { data: order, isLoading, error } = useOrder(orderId);
  const { data: statusesData } = useStatuses();
  const updateStatus = useUpdateOrderStatus();

  // Fetch currency details
  const { data: currencyDetails } = useCurrency(order?.currencyCode || "");

  const statusColors: Record<string, string> = {
    Pending: "bg-yellow-100 text-yellow-800 border-yellow-200",
    Paid: "bg-green-100 text-green-800 border-green-200",
    Shipped: "bg-purple-100 text-purple-800 border-purple-200",
    Fulfilled: "bg-blue-100 text-blue-800 border-blue-200",
    Completed: "bg-blue-100 text-blue-800 border-blue-200",
    Cancelled: "bg-red-100 text-red-800 border-red-200",
  };

  const handleStatusChange = async (newStatus: OrderStatus) => {
    if (order && order.status !== newStatus) {
      try {
        await updateStatus.mutateAsync({ id: order.id, status: newStatus });
      } catch (error) {
        console.error("Failed to update status:", error);
      }
    }
  };

  if (isLoading) {
    return (
      <div className="flex items-center justify-center py-12">
        <Loader2 className="h-8 w-8 animate-spin text-indigo-600" />
      </div>
    );
  }

  if (error || !order) {
    return (
      <div className="text-center py-12">
        <p className="text-red-600">Failed to load order details.</p>
        <button
          onClick={() => router.back()}
          className="mt-4 text-indigo-600 hover:text-indigo-700"
        >
          Go back
        </button>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center gap-4">
        <button
          onClick={() => router.back()}
          className="p-2 hover:bg-gray-100 rounded-lg transition-colors"
        >
          <ArrowLeft className="h-5 w-5 text-gray-600" />
        </button>
        <div>
          <h1 className="text-2xl font-bold text-gray-900">
            Order #{order.id.slice(0, 8)}
          </h1>
          <p className="text-gray-600">
            Created on{" "}
            {new Date(order.createdAt).toLocaleDateString("en-ZA", {
              weekday: "long",
              year: "numeric",
              month: "long",
              day: "numeric",
            })}
          </p>
        </div>
      </div>

      {/* Order Details */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Main Details */}
        <div className="lg:col-span-2 space-y-6">
          {/* Line Items */}
          <div className="bg-white rounded-xl shadow-sm border border-gray-100 overflow-hidden">
            <div className="px-6 py-4 border-b border-gray-100 flex justify-between items-center">
              <h2 className="text-lg font-semibold text-gray-900">
                Line Items
              </h2>
              {order.status === "Pending" && (
                <button
                  onClick={() => setShowAddLineItems(!showAddLineItems)}
                  className="inline-flex items-center gap-1 text-sm text-indigo-600 hover:text-indigo-700"
                >
                  <Plus className="h-4 w-4" />
                  Add Items
                </button>
              )}
            </div>

            {/* Add Line Items Form */}
            {showAddLineItems && (
              <AddLineItemsForm
                orderId={order.id}
                onClose={() => setShowAddLineItems(false)}
              />
            )}

            <table className="min-w-full divide-y divide-gray-200">
              <thead className="bg-gray-50">
                <tr>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Product SKU
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Quantity
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Unit Price
                  </th>
                  <th className="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Subtotal
                  </th>
                </tr>
              </thead>
              <tbody className="bg-white divide-y divide-gray-200">
                {order.lineItems?.map((item) => (
                  <tr key={item.id}>
                    <td className="px-6 py-4 whitespace-nowrap font-medium text-gray-900">
                      {item.productSku}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-gray-600">
                      {item.quantity}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-gray-600">
                      {order.currencyCode}{" "}
                      {item.unitPrice.toLocaleString("en-ZA", {
                        minimumFractionDigits: 2,
                      })}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-right font-medium text-gray-900">
                      {order.currencyCode}{" "}
                      {(item.quantity * item.unitPrice).toLocaleString(
                        "en-ZA",
                        { minimumFractionDigits: 2 }
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
              <tfoot className="bg-gray-50">
                <tr>
                  <td
                    colSpan={3}
                    className="px-6 py-4 text-right font-semibold text-gray-900"
                  >
                    Total:
                  </td>
                  <td className="px-6 py-4 text-right font-bold text-gray-900">
                    {order.currencyCode}{" "}
                    {order.totalAmount.toLocaleString("en-ZA", {
                      minimumFractionDigits: 2,
                    })}
                  </td>
                </tr>
              </tfoot>
            </table>
          </div>
        </div>

        {/* Sidebar */}
        <div className="space-y-6">
          {/* Status Card */}
          <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
            <h3 className="text-sm font-medium text-gray-500 mb-3">
              Order Status
            </h3>
            <div
              className={`inline-flex items-center px-4 py-2 rounded-lg text-sm font-medium border ${
                statusColors[order.status]
              }`}
            >
              {order.status}
            </div>

            {/* Status Actions */}
            <div className="mt-4 space-y-2">
              <p className="text-sm text-gray-500">Update status:</p>
              <div className="flex flex-wrap gap-2">
                {statusesData?.map((status) => (
                  <button
                    key={status.id}
                    onClick={() =>
                      handleStatusChange(status.name as OrderStatus)
                    }
                    disabled={
                      order.status === status.name || updateStatus.isPending
                    }
                    className={`px-3 py-1 rounded-md text-sm font-medium transition-colors disabled:opacity-50 disabled:cursor-not-allowed ${
                      order.status === status.name
                        ? "bg-gray-100 text-gray-400"
                        : "bg-gray-100 text-gray-700 hover:bg-gray-200"
                    }`}
                  >
                    {status.name}
                  </button>
                ))}
              </div>
            </div>
          </div>

          {/* Currency Info */}
          <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
            <h3 className="text-sm font-medium text-gray-500 mb-3">Currency</h3>
            <div className="flex items-center gap-2">
              <span className="text-2xl font-bold text-gray-900">
                {order.currencyCode}
              </span>
              <span className="text-gray-600">
                {currencyDetails?.name || order.currencyCode}
              </span>
            </div>
          </div>

          {/* Order Info */}
          <div className="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
            <h3 className="text-sm font-medium text-gray-500 mb-3">
              Order Information
            </h3>
            <dl className="space-y-2 text-sm">
              <div className="flex justify-between">
                <dt className="text-gray-500">Order ID</dt>
                <dd className="text-gray-900 font-mono">{order.id}</dd>
              </div>
              <div className="flex justify-between">
                <dt className="text-gray-500">Customer ID</dt>
                <dd className="text-gray-900 font-mono text-xs">
                  {order.customerId}
                </dd>
              </div>
              <div className="flex justify-between">
                <dt className="text-gray-500">Items Count</dt>
                <dd className="text-gray-900">
                  {order.lineItems?.length ?? 0}
                </dd>
              </div>
            </dl>
          </div>
        </div>
      </div>
    </div>
  );
}

// Component for adding line items to an existing order
function AddLineItemsForm({
  orderId,
  onClose,
}: {
  orderId: string;
  onClose: () => void;
}) {
  const { data: products, isLoading: productsLoading } = useProducts();
  const addLineItems = useAddLineItems();
  const [lineItems, setLineItems] = useState<CreateOrderLineItemRequest[]>([
    { productSku: "", quantity: 1, unitPrice: 0 },
  ]);
  const [error, setError] = useState<string | null>(null);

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

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);

    // Validate
    const invalidItems = lineItems.some(
      (item) =>
        !item.productSku.trim() || item.quantity < 1 || item.unitPrice <= 0
    );
    if (invalidItems) {
      setError(
        "All line items must have valid product, quantity (≥1), and price (>0)"
      );
      return;
    }

    try {
      await addLineItems.mutateAsync({ orderId, lineItems });
      onClose();
    } catch (err: unknown) {
      const apiError = err as { detail?: string };
      setError(apiError.detail || "Failed to add line items");
    }
  };

  return (
    <div className="px-6 py-4 bg-gray-50 border-b border-gray-200">
      <form onSubmit={handleSubmit} className="space-y-4">
        <div className="flex items-center justify-between">
          <h3 className="text-sm font-medium text-gray-700">
            Add New Line Items
          </h3>
          <button
            type="button"
            onClick={addLineItem}
            className="text-sm text-indigo-600 hover:text-indigo-700"
          >
            + Add Another
          </button>
        </div>

        {productsLoading ? (
          <div className="flex items-center justify-center py-4">
            <Loader2 className="h-5 w-5 animate-spin text-indigo-600" />
            <span className="ml-2 text-gray-600">Loading products...</span>
          </div>
        ) : (
          <div className="space-y-2">
            {lineItems.map((item, index) => (
              <div key={index} className="flex gap-2 items-start">
                <select
                  value={item.productSku}
                  onChange={(e) => {
                    const product = products?.find(
                      (p) => p.sku === e.target.value
                    );
                    updateLineItem(index, "productSku", e.target.value);
                    if (product) {
                      updateLineItem(index, "unitPrice", product.unitPrice);
                    }
                  }}
                  className="flex-1 px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 text-sm"
                >
                  <option value="">Select product</option>
                  {products?.map((product) => (
                    <option key={product.sku} value={product.sku}>
                      {product.sku} - {product.name} ({product.currencyCode}{" "}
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
                  className="w-20 px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 text-sm"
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
                  className="w-28 px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 text-sm"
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
            ))}
          </div>
        )}

        {error && <p className="text-red-500 text-sm">{error}</p>}

        <div className="flex gap-3">
          <button
            type="button"
            onClick={onClose}
            className="px-4 py-2 border border-gray-300 rounded-lg hover:bg-gray-100 transition-colors text-sm"
          >
            Cancel
          </button>
          <button
            type="submit"
            disabled={addLineItems.isPending}
            className="px-4 py-2 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700 disabled:opacity-50 transition-colors inline-flex items-center gap-2 text-sm"
          >
            {addLineItems.isPending && (
              <Loader2 className="h-4 w-4 animate-spin" />
            )}
            Add Line Items
          </button>
        </div>
      </form>
    </div>
  );
}
