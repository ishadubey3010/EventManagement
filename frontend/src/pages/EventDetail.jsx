import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { api } from "../api.js";
import { useAuth } from "../auth.jsx";
import { fmt } from "../format.js";

export default function EventDetail() {
  const { id } = useParams();
  const { isLoggedIn } = useAuth();
  const [ev, setEv] = useState(null);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);

  const load = () => api(`/api/events/${id}`).then(setEv).catch((e) => setError(e.message));

  useEffect(() => {
    load();
  }, [id]);

  async function book() {
    setBusy(true);
    setMessage("");
    setError("");
    try {
      const b = await api("/api/bookings", { method: "POST", body: { eventId: Number(id) } });
      setMessage(
        b.status === "Confirmed"
          ? "You're in! Your seat is confirmed."
          : `The event is full. You're #${b.waitlistPosition} on the waitlist.`
      );
      await load();
    } catch (e) {
      setError(e.message);
    } finally {
      setBusy(false);
    }
  }

  if (!ev) return error ? <p className="error">{error}</p> : <p className="muted">Loading…</p>;

  const seatsLeft = Math.max(ev.capacity - ev.confirmedCount, 0);
  return (
    <div className="card">
      <div className="row">
        <span className="tag">{ev.categoryName}</span>
        <span className={`badge ${ev.status}`}>{ev.status}</span>
      </div>
      <h1>{ev.title}</h1>
      <p className="muted">{fmt(ev.startDate)} to {fmt(ev.endDate)} · {ev.venue}</p>
      <p>{ev.description || "No description provided."}</p>
      <p>
        <strong>{ev.confirmedCount}</strong> / {ev.capacity} confirmed ·{" "}
        <strong>{ev.waitlistCount}</strong> on waitlist
      </p>
      {message && <p className="success">{message}</p>}
      {error && <p className="error">{error}</p>}
      {ev.status === "Published" &&
        (isLoggedIn ? (
          <button className="btn" onClick={book} disabled={busy}>
            {seatsLeft ? "Book my seat" : "Join waitlist"}
          </button>
        ) : (
          <Link className="btn" to="/login">Log in to book</Link>
        ))}
    </div>
  );
}