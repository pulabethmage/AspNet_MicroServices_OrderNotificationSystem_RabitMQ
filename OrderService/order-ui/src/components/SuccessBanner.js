export default function SuccessBanner({ success }) {
  if (!success) return null;

  return (
    <div className="mb-8 bg-emerald-500/10 border border-emerald-500/30 rounded-2xl p-6 animate-fade-in">
      <div className="flex items-start gap-3">
        <span className="text-2xl">✅</span>
        <div>
          <p className="font-bold text-emerald-400 text-lg">
            Order Placed Successfully!
          </p>
          <p className="text-slate-300 text-sm mt-1">{success.message}</p>
          <div className="mt-3 grid grid-cols-2 gap-2 text-sm">
            <div className="bg-white/5 rounded-lg px-3 py-2">
              <span className="text-slate-500">Order ID</span>
              <p className="text-white font-mono text-xs truncate">
                {success.orderId}
              </p>
            </div>
            <div className="bg-white/5 rounded-lg px-3 py-2">
              <span className="text-slate-500">Amount</span>
              <p className="text-emerald-400 font-bold">
                ${success.totalAmount}
              </p>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}