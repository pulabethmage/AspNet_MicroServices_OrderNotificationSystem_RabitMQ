export default function BackgroundDecoration() {
  return (
    <div className="fixed inset-0 overflow-hidden pointer-events-none">
      <div className="absolute -top-40 -right-40 w-96 h-96 bg-violet-600 rounded-full opacity-10 blur-3xl" />
      <div className="absolute top-1/2 -left-40 w-96 h-96 bg-cyan-500 rounded-full opacity-10 blur-3xl" />
      <div className="absolute -bottom-40 right-1/3 w-96 h-96 bg-fuchsia-600 rounded-full opacity-10 blur-3xl" />
    </div>
  );
}
