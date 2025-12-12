"use client";

import { Users, ShoppingCart, DollarSign, TrendingUp } from "lucide-react";
import { useCustomers } from "@/hooks/useCustomers";
import { useOrders } from "@/hooks/useOrders";

export default function DashboardPage() {
  const { data: customersData, isLoading: customersLoading } = useCustomers({
    pageSize: 1,
  });
  const { data: ordersData, isLoading: ordersLoading } = useOrders({
    pageSize: 100,
  });

  const totalCustomers = customersData?.totalCount ?? 0;
  const totalOrders = ordersData?.totalCount ?? 0;
  const totalRevenue =
    ordersData?.items?.reduce((sum, order) => sum + order.totalAmount, 0) ?? 0;
  const pendingOrders =
    ordersData?.items?.filter((o) => o.status === "Pending").length ?? 0;

  const stats = [
    {
      name: "Total Customers",
      value: customersLoading ? "-" : totalCustomers.toLocaleString(),
      icon: Users,
      color: "bg-blue-500",
    },
    {
      name: "Total Orders",
      value: ordersLoading ? "-" : totalOrders.toLocaleString(),
      icon: ShoppingCart,
      color: "bg-green-500",
    },
    {
      name: "Pending Orders",
      value: ordersLoading ? "-" : pendingOrders.toLocaleString(),
      icon: TrendingUp,
      color: "bg-yellow-500",
    },
    {
      name: "Total Revenue",
      value: ordersLoading
        ? "-"
        : `R ${totalRevenue.toLocaleString("en-ZA", {
            minimumFractionDigits: 2,
          })}`,
      icon: DollarSign,
      color: "bg-indigo-500",
    },
  ];

  return (
    <div className="space-y-8">
      <div>
        <h1 className="text-2xl font-bold text-gray-900">Dashboard</h1>
        <p className="text-gray-600 mt-1">
          Overview of your SADC order management system
        </p>
      </div>

      {/* Stats Grid */}
      <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-4">
        {stats.map((stat) => (
          <div
            key={stat.name}
            className="bg-white rounded-xl shadow-sm border border-gray-100 p-6"
          >
            <div className="flex items-center gap-4">
              <div className={`${stat.color} p-3 rounded-lg`}>
                <stat.icon className="h-6 w-6 text-white" />
              </div>
              <div>
                <p className="text-sm text-gray-600">{stat.name}</p>
                <p className="text-2xl font-semibold text-gray-900 mt-1">
                  {stat.value}
                </p>
              </div>
            </div>
          </div>
        ))}
      </div>

      {/* Recent Orders */}
      <div className="bg-white rounded-xl shadow-sm border border-gray-100">
        <div className="px-6 py-4 border-b border-gray-100">
          <h2 className="text-lg font-semibold text-gray-900">Recent Orders</h2>
        </div>
        <div className="divide-y divide-gray-100">
          {ordersLoading ? (
            <div className="px-6 py-8 text-center text-gray-500">
              Loading...
            </div>
          ) : ordersData?.items?.length === 0 ? (
            <div className="px-6 py-8 text-center text-gray-500">
              No orders yet. Create your first order!
            </div>
          ) : (
            ordersData?.items?.slice(0, 5).map((order) => (
              <div
                key={order.id}
                className="px-6 py-4 flex items-center justify-between hover:bg-gray-50"
              >
                <div>
                  <p className="font-medium text-gray-900">
                    Order #{order.id.slice(0, 8)}
                  </p>
                  <p className="text-sm text-gray-500">
                    {order.lineItems?.length ?? 0} items • {order.currencyCode}
                  </p>
                </div>
                <div className="text-right">
                  <p className="font-medium text-gray-900">
                    {order.totalAmount.toLocaleString("en-ZA", {
                      minimumFractionDigits: 2,
                    })}
                  </p>
                  <span
                    className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${
                      order.status === "Paid"
                        ? "bg-green-100 text-green-800"
                        : order.status === "Pending"
                        ? "bg-yellow-100 text-yellow-800"
                        : order.status === "Fulfilled"
                        ? "bg-blue-100 text-blue-800"
                        : "bg-red-100 text-red-800"
                    }`}
                  >
                    {order.status}
                  </span>
                </div>
              </div>
            ))
          )}
        </div>
      </div>
    </div>
  );
}
