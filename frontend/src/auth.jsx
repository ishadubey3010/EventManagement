import { createContext, useContext, useState } from "react";
import { api, getAuth, setAuth, clearAuth } from "./api.js";

const AuthContext = createContext(null);
export const useAuth = () => useContext(AuthContext);

export function AuthProvider({ children }) {
  const [auth, setAuthState] = useState(getAuth());

  async function authenticate(path, body) {
    const data = await api(path, { method: "POST", body });
    setAuth(data);
    setAuthState(data);
  }

  const value = {
    user: auth,
    isLoggedIn: !!auth,
    hasRole: (...roles) => !!auth && roles.some((r) => auth.roles.includes(r)),
    login: (email, password) => authenticate("/api/auth/login", { email, password }),
    register: (fullName, email, password) =>
      authenticate("/api/auth/register", { fullName, email, password }),
    logout: () => {
      clearAuth();
      setAuthState(null);
    },
  };
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}