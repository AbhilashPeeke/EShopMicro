import { BrowserRouter, Link, Navigate, Route, Routes, useNavigate } from "react-router-dom";
import Login from "./pages/Login";
import Products from "./pages/Products";
import Orders from "./pages/Orders";

function Protected({ children }: { children: JSX.Element }) {
  return localStorage.getItem("token") ? children : <Navigate to="/login" replace />;
}

function Nav() {
  const nav = useNavigate();
  if (!localStorage.getItem("token")) return null;
  return (
    <nav>
      <Link to="/">Products</Link>
      <Link to="/orders">My Orders</Link>
      <button className="link" onClick={() => { localStorage.removeItem("token"); nav("/login"); }}>
        Logout
      </button>
    </nav>
  );
}

export default function App() {
  return (
    <BrowserRouter>
      <Nav />
      <main>
        <Routes>
          <Route path="/login" element={<Login />} />
          <Route path="/" element={<Protected><Products /></Protected>} />
          <Route path="/orders" element={<Protected><Orders /></Protected>} />
        </Routes>
      </main>
    </BrowserRouter>
  );
}