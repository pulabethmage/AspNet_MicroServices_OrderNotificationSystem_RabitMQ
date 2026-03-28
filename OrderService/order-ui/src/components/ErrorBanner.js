export default function ErrorBanner({ error }) {
  if (!error) return null;

  return (
    <div className="mb-8 bg-red-500/10 border border-red-500/30 rounded-2xl p-4 text-red-400 flex items-center gap-2">
      <span>⚠️</span> {error}
    </div>
  );
}