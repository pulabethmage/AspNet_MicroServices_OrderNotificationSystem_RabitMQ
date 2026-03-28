export default function Header() {
  return (
    <div className="mb-12 text-center">
      <div className="inline-flex items-center gap-2 bg-white/5 border border-white/10 rounded-full px-4 py-1.5 text-sm text-cyan-400 mb-4">
        <span className="w-2 h-2 rounded-full bg-cyan-400 animate-pulse" />
        RabbitMQ Connected
      </div>
      <h1 className="text-5xl font-black tracking-tight bg-gradient-to-r from-cyan-400 via-violet-400 to-fuchsia-400 bg-clip-text text-transparent">
        Order System
      </h1>
      <p className="mt-3 text-slate-400 text-lg">
        Place an order and watch the notification fire through RabbitMQ
      </p>
    </div>
  );
}