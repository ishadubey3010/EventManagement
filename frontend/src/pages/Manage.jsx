import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { api } from "../api.js";
import { useAuth } from "../auth.jsx";
import { fmt } from "../format.js";

export default function Manage() {
  const { hasRole } = useAuth();
  const allowed = hasRole("Admin", "Organiser");
  const [items, setItems] = useState(null);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");

  const load = () =>
    api("/api/events/mine?pageSize=50").then((r) => setItems(r.items)).catch((e) => setError(e.message));

  useEffect(() => {
    if (allowed) load();
  }, [allowed]);

  if (!allowed) return <p className="error">Only organisers and admins can manage events.</p>;

  async function act(done, request, confirmText) {
    if (confirmText && !window.confirm(confirmText)) return;
    setError("");
    setMessage("");
    try {
      await request();
      setMessage(done);
      await load();
    } catch (e) {
      setError(e.message);
    }
  }

  return (
    <>
      <div className="row">
        <h1>Manage events</h1>
        <Link className="btn" to="/manage/new">+ New event</Link>
      </div>
      {message && <p className="success">{message}</p>}
      {error && <p className="error">{error}</p>}
      {!items && !error && <p className="muted">Loading…</p>}
      {items && items.length === 0 && <p className="muted">You haven&apos;t created any events yet.</p>}
      <div className="list">
        {items?.map((e) => (
          <div className="card" key={e.id}>
            <div className="row">
              <div>
                <strong>{e.title}</strong> <span className={`badge ${e.status}`}>{e.status}</span>
                <p className="muted">
                  {fmt(e.startDate)} · {e.venue} · {e.confirmedCount}/{e.capacity} confirmed ·{" "}
                  {e.waitlistCount} waitlisted
                </p>
              </div>
            </div>
            <div className="actions">
              <Link className="btn ghost small" to={`/events/${e.id}`}>View</Link>
              {e.status !== "Cancelled" && e.status !== "Completed" && (
                <Link className="btn ghost small" to={`/manage/${e.id}/edit`}>Edit</Link>
              )}
              <Link className="btn ghost small" to={`/manage/${e.id}/attendees`}>Attendees</Link>
              {e.status === "Draft" && (
                <button className="btn small"
                  onClick={() => act("Event published.", () => api(`/api/events/${e.id}/publish`, { method: "POST" }))}>
                  Publish
                </button>
              )}
              {(e.status === "Draft" || e.status === "Published") && (
                <button className="btn ghost small"
                  onClick={() => act("Event cancelled.", () => api(`/api/events/${e.id}/cancel`, { method: "POST" }),
                    "Cancel this event? All its bookings will be cancelled.")}>
                  Cancel event
                </button>
              )}
              <button className="btn danger small"
                onClick={() => act("Event deleted.", () => api(`/api/events/${e.id}`, { method: "DELETE" }),
                  "Delete this event permanently?")}>
                Delete
              </button>
            </div>
          </div>
        ))}
      </div>
    </>
  );
}