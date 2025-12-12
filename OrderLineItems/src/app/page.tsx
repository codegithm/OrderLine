"use client";

import { useIsAuthenticated } from "@azure/msal-react";
import { useRouter } from "next/navigation";
import { useEffect } from "react";
import { LoginButton } from "@/components/auth/LoginButton";
import { Building2, ShoppingCart, Users } from "lucide-react";

export default function Home() {
  const isAuthenticated = useIsAuthenticated();
  const router = useRouter();

  useEffect(() => {
    if (isAuthenticated) {
      router.push("/dashboard");
    }
  }, [isAuthenticated, router]);

  return (
    <main className="min-h-screen flex flex-col items-center justify-center p-8">
      <div className="max-w-4xl mx-auto text-center">
        <div className="mb-8">
          <h1 className="text-4xl font-bold text-gray-900 mb-4">
            OrderLineItems
          </h1>
          <p className="text-xl text-gray-600 mb-2">
            SADC Order Management System
          </p>
          <p className="text-gray-500">
            Manage customers and orders across Southern African Development
            Community countries
          </p>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-12">
          <div className="bg-white rounded-lg shadow-md p-6">
            <Users className="w-12 h-12 text-primary-600 mx-auto mb-4" />
            <h3 className="text-lg font-semibold mb-2">Customer Management</h3>
            <p className="text-gray-500 text-sm">
              Create and manage customers with SADC country validation
            </p>
          </div>
          <div className="bg-white rounded-lg shadow-md p-6">
            <ShoppingCart className="w-12 h-12 text-primary-600 mx-auto mb-4" />
            <h3 className="text-lg font-semibold mb-2">Order Processing</h3>
            <p className="text-gray-500 text-sm">
              Create orders with line items and currency validation
            </p>
          </div>
          <div className="bg-white rounded-lg shadow-md p-6">
            <Building2 className="w-12 h-12 text-primary-600 mx-auto mb-4" />
            <h3 className="text-lg font-semibold mb-2">SADC Compliance</h3>
            <p className="text-gray-500 text-sm">
              Support for all 16 SADC countries and their currencies
            </p>
          </div>
        </div>

        <div className="bg-white rounded-lg shadow-lg p-8">
          <h2 className="text-2xl font-semibold mb-4">Get Started</h2>
          <p className="text-gray-600 mb-6">
            Sign in with your Microsoft account to access the system
          </p>
          <LoginButton />
        </div>

        <div className="mt-8 text-sm text-gray-500">
          <p>
            Supported countries: Angola, Botswana, Comoros, DRC, Eswatini,
            Lesotho, Madagascar, Malawi, Mauritius, Mozambique, Namibia,
            Seychelles, South Africa, Tanzania, Zambia, Zimbabwe
          </p>
        </div>
      </div>
    </main>
  );
}
