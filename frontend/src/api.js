const KEY = "eventms.auth";

export function getAuth() {
  try {
    const a = JSON.parse(localStorage.getItem(KEY));
    if (a && new Date(a.expiresAt) > new Date()) return a;
  } catch {
    /* ignore */
  }
  localStorage.removeItem(KEY);
  return null;
}
export const setAuth = (a) => localStorage.setItem(KEY, JSON.stringify(a));
export const clearAuth = () => localStorage.removeItem(KEY);

function messageFrom(data, status) {
  if (!data) {
    if (status === 401) return "Please log in.";
    if (status === 403) return "You don't have permission to do that.";
    return `Request failed (${status}).`;
  }
  if (data.error) return data.error;
  if (Array.isArray(data.errors)) return data.errors.join(" ");
  if (data.errors && typeof data.errors === "object") return Object.values(data.errors).flat().join(" ");
  return data.title || `Request failed (${status}).`;
}

export async function api(path, { method = "GET", body } = {}) {
  const headers = { "Content-Type": "application/json" };
  const auth = getAuth();
  if (auth) headers.Authorization = `Bearer ${auth.token}`;

  const res = await fetch(path, { method, headers, body: body ? JSON.stringify(body) : undefined });
  const text = await res.text();
  let data = null;
  try {
    data = text ? JSON.parse(text) : null;
  } catch {
    data = null;
  }
  if (!res.ok) throw new Error(messageFrom(data, res.status));
  return data;
}