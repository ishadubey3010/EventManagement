import { useEffect, useState } from "react";
import { api } from "../api.js";
import { useAuth } from "../auth.jsx";
import { fmt } from "../format.js";

const ROLES = ["Participant", "Organiser", "Admin"];

export default function Admin() {
  const { user, hasRole } = useAuth();
  const isAdmin = hasRole("Admin");
  const [summary, setSummary] = useState(null);
  const [users, setUsers] = useState(null);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");

  const load = () =>
    Promise.all([api("/api/admin/reports/summary"), api("/api/admin/users")])
      .then(([s, u]) => {
        setSummary(s);
        setUsers(u);
      })
      .catch((e) => setError(e.message));

  useEffect(() => {
    if (isAdmin) load();
  }, [isAdmin]);

  if (!isAdmin) return <p className="error">Admins only.</p>;

  async function changeRole(email, role) {
    setError("");
    setMessage("");
    try {
      const msg = await api("/api/admin/users/role", { method: "POST", body: { email, role } });
      setMessage(`${msg} They must log in again for it to take effect.`);
      await load();
    } catch (e) {
      setError(e.message);
    }
  }

  return (
    <>
      <h1>Admin dashboard</h1>
      {message && <p className="success">{message}</p>}
      {error && <p className="error">{error}</p>}
      {!summary && !error && <p className="muted">Loading…</p>}

      {summary && (
        <>
          <div className="stats">
            <div className="stat"><b>{summary.totalUsers}</b><span>Users</span></div>
            <div className="stat"><b>{summary.totalEvents}</b><span>Events</span></div>
            <div className="stat"><b>{summary.publishedEvents}</b><span>Published</span></div>
            <div className="stat"><b>{summary.confirmedBookings}</b><span>Confirmed bookings</span></div>
            <div className="stat"><b>{summary.waitlistedBookings}</b><span>Waitlisted</span></div>
            <div className="stat"><b>{summary.cancelledBookings}</b><span>Cancelled</span></div>
          </div>

          <h2>Capacity usage</h2>
          <div className="card table-wrap">
            <table>
              <thead>
                <tr><th>Event</th><th>Date</th><th>Status</th><th>Confirmed</th><th>Waitlist</th><th>Usage</th></tr>
              </thead>
              <tbody>
                {summary.events.map((e) => (
                  <tr key={e.eventId}>
                    <td>{e.title}</td>
                    <td>{fmt(e.startDate)}</td>
                    <td><span className={`badge ${e.status}`}>{e.status}</span></td>
                    <td>{e.confirmed}/{e.capacity}</td>
                    <td>{e.waitlisted}</td>
                    <td>
                      <div className="bar"><div style={{ width: `${Math.min(e.utilizationPercent, 100)}%` }} /></div>
                      <small className="muted">{e.utilizationPercent}%</small>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}

      <h2>Users and roles</h2>
      {users && (
        <div className="card table-wrap">
          <table>
            <thead><tr><th>Name</th><th>Email</th><th>Role</th></tr></thead>
            <tbody>
              {users.map((u) => (
                <tr key={u.id}>
                  <td>{u.fullName}</td>
                  <td>{u.email}</td>
                  <td>
                    <select
                      value={u.roles[0] ?? "Participant"}
                      disabled={u.email === user.email}
                      onChange={(e) => changeRole(u.email, e.target.value)}
                    >
                      {ROLES.map((r) => <option key={r}>{r}</option>)}
                    </select>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </>
  );
}