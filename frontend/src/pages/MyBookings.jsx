import { useEffect, useState } from "react";
import { Link, Navigate } from "react-router-dom";
import { api } from "../api.js";
import { useAuth } from "../auth.jsx";
import { fmt } from "../format.js";

export default function MyBookings() {
  const { isLoggedIn } = useAuth();
  const [items, setItems] = useState(null);
  const [error, setError] = useState("");

  const load = () => api("/api/bookings/my").then(setItems).catch((e) => setError(e.message));

  useEffect(() => {
    if (isLoggedIn) load();
  }, [isLoggedIn]);

  if (!isLoggedIn) return <Navigate to="/login" replace />;

  async function cancel(id) {
    if (!window.confirm("Cancel this booking?")) return;
    setError("");
    try {
      await api(`/api/bookings/${id}/cancel`, { method: "POST" });
      await load();
    } catch (e) {
      setError(e.message);
    }
  }

  return (
    <>
      <h1>My bookings</h1>
      {error && <p className="error">{error}</p>}
      {!items && !error && <p className="muted">Loading…</p>}
      {items && items.length === 0 && (
        <p className="muted">No bookings yet. <Link to="/events">Browse events</Link></p>
      )}
      <div className="list">
        {items?.map((b) => (
          <div className="card row" key={b.id}>
            <div>
              <Link to={`/events/${b.eventId}`}><strong>{b.eventTitle}</strong></Link>
              <p className="muted">{fmt(b.eventStartDate)}</p>
              {b.status === "Waitlisted" && <p className="muted">Waitlist position: #{b.waitlistPosition}</p>}
            </div>
            <div className="row">
              <span className={`badge ${b.status}`}>{b.status}</span>
              {b.status !== "Cancelled" && (
                <button className="btn danger" onClick={() => cancel(b.id)}>Cancel</button>
              )}
            </div>
          </div>
        ))}
      </div>
    </>
  );
}