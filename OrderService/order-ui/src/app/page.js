"use client";

import { useState, useEffect } from "react";
import BackgroundDecoration from "../components/BackgroundDecoration";
import Header from "../components/Header";
import OrderForm from "../components/OrderForm";
import SuccessBanner from "../components/SuccessBanner";
import ErrorBanner from "../components/ErrorBanner";
import OrderHistory from "../components/OrderHistory";
import Footer from "../components/Footer";

const API_URL = "http://localhost:5096/api/orders";

export default function Home() {
  const [form, setForm] = useState({
    customerName: "",
    customerEmail: "",
    totalAmount: "",
  });
  const [orders, setOrders] = useState([]);
  const [loading, setLoading] = useState(false);
  const [success, setSuccess] = useState(null);
  const [error, setError] = useState(null);

  // Fetch orders on load
  useEffect(() => {
    fetchOrders();
  }, []);

  // Auto-refresh orders every 3 seconds
  useEffect(() => {
    const interval = setInterval(() => {
      fetchOrders();
    }, 3000);

    return () => clearInterval(interval); // cleanup on unmount
  }, []);

  const fetchOrders = async () => {
    try {
      const res = await fetch(API_URL);
      const data = await res.json();
      setOrders(data);
    } catch {
      console.error("Could not fetch orders");
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setSuccess(null);
    setError(null);

    try {
      const res = await fetch(API_URL, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          customerName: form.customerName,
          customerEmail: form.customerEmail,
          totalAmount: parseFloat(form.totalAmount),
        }),
      });

      if (!res.ok) throw new Error("Failed to place order");

      const data = await res.json();
      setSuccess(data);
      setForm({ customerName: "", customerEmail: "", totalAmount: "" });
      await fetchOrders(); // refresh order list
    } catch (err) {
      setError("Something went wrong. Is OrderService running?");
    } finally {
      setLoading(false);
    }
  };

  return (
    <main className="min-h-screen bg-gradient-to-br from-slate-950 via-indigo-950 to-slate-900 text-white font-sans">
      <BackgroundDecoration />

      <div className="relative z-10 max-w-4xl mx-auto px-6 py-12">
        <Header />

        <OrderForm form={form} setForm={setForm} handleSubmit={handleSubmit} loading={loading} />

        <SuccessBanner success={success} />

        <ErrorBanner error={error} />

        <OrderHistory orders={orders} fetchOrders={fetchOrders} />

        <Footer />
      </div>
    </main>
  );
}
