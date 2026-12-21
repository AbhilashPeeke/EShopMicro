import { useEffect, useState } from "react";
import { api, type Order } from "../api";

export default function Orders() {
  const [orders, setOrders] = useState<Order[]>([]);
  useEffect(() => {
    api.get<Order[]>("/orders/api/orders").then((r) => setOrders(r.data));
  }, []);

  return (
    <div>
      <h2>Orders</h2>
      <table>
        <thead><tr><th>#</th><th>Product</th><th>Qty</th><th>Total</th><th>Status</th></tr></thead>
        <tbody>
          {orders.map((o) => (
            <tr key={o.id}>
              <td>{o.id}</td><td>{o.productName}</td><td>{o.quantity}</td>
              <td>{o.totalAmount}</td><td>{o.status}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}