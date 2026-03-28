export default function OrderHistory({ orders, fetchOrders }) {
  return (
    <div className="bg-white/5 backdrop-blur-sm border border-white/10 rounded-3xl p-8 shadow-2xl">
      <div className="flex items-center justify-between mb-6">
        <h2 className="text-xl font-bold text-white flex items-center gap-2">
          <span className="w-8 h-8 rounded-xl bg-gradient-to-br from-fuchsia-500 to-violet-600 flex items-center justify-center text-sm">
            ≡
          </span>
          Order History
        </h2>
        <button
          onClick={fetchOrders}
          className="text-sm text-slate-400 hover:text-white border border-white/10 hover:border-white/30 rounded-lg px-3 py-1.5 transition"
        >
          ↻ Refresh
        </button>
      </div>

      {orders.length === 0 ? (
        <div className="text-center py-16 text-slate-600">
          <p className="text-4xl mb-3">📭</p>
          <p>No orders yet. Place your first order above!</p>
        </div>
      ) : (
        <div className="overflow-x-auto">
          <table className="w-full text-sm">
            <thead>
              <tr className="text-slate-500 border-b border-white/5">
                <th className="text-left pb-3 font-medium">Customer</th>
                <th className="text-left pb-3 font-medium">Email</th>
                <th className="text-right pb-3 font-medium">Amount</th>
                <th className="text-left pb-3 font-medium">Placed At</th>
                <th className="text-left pb-3 font-medium">Status</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-white/5">
              {orders.map((order) => (
                <tr
                  key={order.orderId}
                  className="hover:bg-white/5 transition group"
                >
                  <td className="py-3.5 pr-4 font-medium text-white">
                    {order.customerName}
                  </td>
                  <td className="py-3.5 pr-4 text-slate-400">
                    {order.customerEmail}
                  </td>
                  <td className="py-3.5 pr-4 text-right font-bold text-cyan-400">
                    ${Number(order.totalAmount).toFixed(2)}
                  </td>
                  <td className="py-3.5 pr-4 text-slate-500 text-xs">
                    {new Date(order.placedAt).toLocaleString()}
                  </td>
                  <td className="py-3.5">
                    <span
                      className={`inline-flex items-center gap-1.5 rounded-full px-2.5 py-0.5 text-xs font-medium border
                      ${
                        order.status === "Notified"
                          ? "bg-emerald-500/10 text-emerald-400 border-emerald-500/20"
                          : "bg-amber-500/10 text-amber-400 border-amber-500/20"
                      }`}
                    >
                      <span
                        className={`w-1.5 h-1.5 rounded-full 
                        ${order.status === "Notified" ? "bg-emerald-400" : "bg-amber-400 animate-pulse"}`}
                      />
                      {order.status}
                    </span>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}