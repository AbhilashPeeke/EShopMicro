import { useEffect, useState } from "react";
import { api, getRole, type Product } from "../api";

export default function Products() {
  const [products, setProducts] = useState<Product[]>([]);
  const [message, setMessage] = useState("");
  const [name, setName] = useState("");
  const [price, setPrice] = useState(0);
  const [stock, setStock] = useState(0);
  const isAdmin = getRole() === "Admin";

  const load = () =>
    api.get<Product[]>("/catalog/api/products").then((r) => setProducts(r.data));

  useEffect(() => { load(); }, []);

  async function order(p: Product) {
    setMessage("");
    try {
      await api.post("/orders/api/orders", { productId: p.id, quantity: 1 });
      setMessage(`Ordered 1 x ${p.name}`);
      setTimeout(load, 1500); // stock drops after the RabbitMQ event
    } catch (e: any) {
      setMessage(e.response?.data?.error ?? "Order failed");
    }
  }

  async function addProduct() {
    await api.post("/catalog/api/products", { name, price, stock });
    setName(""); setPrice(0); setStock(0);
    load();
  }

  return (
    <div>
      <h2>Products</h2>
      {message && <p className="info">{message}</p>}
      <table>
        <thead><tr><th>Name</th><th>Price</th><th>Stock</th><th></th></tr></thead>
        <tbody>
          {products.map((p) => (
            <tr key={p.id}>
              <td>{p.name}</td><td>{p.price}</td><td>{p.stock}</td>
              <td><button disabled={p.stock < 1} onClick={() => order(p)}>Order 1</button></td>
            </tr>
          ))}
        </tbody>
      </table>
      {isAdmin && (
        <div className="card">
          <h3>Add product (Admin)</h3>
          <input placeholder="Name" value={name} onChange={(e) => setName(e.target.value)} />
          <input type="number" placeholder="Price" value={price}
                 onChange={(e) => setPrice(+e.target.value)} />
          <input type="number" placeholder="Stock" value={stock}
                 onChange={(e) => setStock(+e.target.value)} />
          <button onClick={addProduct}>Add</button>
        </div>
      )}
    </div>
  );
}