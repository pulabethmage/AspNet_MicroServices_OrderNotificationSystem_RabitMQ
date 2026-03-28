import "./globals.css";

export const metadata = {
  title: "Order Notification System",
  description: "Microservices learning project with RabbitMQ",
};

export default function RootLayout({ children }) {
  return (
    <html lang="en">
      <body>{children}</body>
    </html>
  );
}
