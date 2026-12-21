import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { api } from "../api";

export default function Login() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [mode, setMode] = useState<"login" | "register">("login");
  const [error, setError] = useState("");
  const nav = useNavigate();

  async function submit() {
    setError("");
    try {
      const res = await api.post(`/identity/api/auth/${mode}`, { email, password });
      localStorage.setItem("token", res.data.token);
      nav("/");
    } catch (e: any) {
      setError(e.response?.data?.error ?? "Request failed");
    }
  }

  return (
    <div className="card">
      <h2>{mode === "login" ? "Login" : "Register"}</h2>
      <input placeholder="Email" value={email} onChange={(e) => setEmail(e.target.value)} />
      <input type="password" placeholder="Password" value={password}
             onChange={(e) => setPassword(e.target.value)} />
      <button onClick={submit}>{mode === "login" ? "Login" : "Register"}</button>
      <button className="link" onClick={() => setMode(mode === "login" ? "register" : "login")}>
        Switch to {mode === "login" ? "register" : "login"}
      </button>
      {error && <p className="error">{error}</p>}
    </div>
  );
}