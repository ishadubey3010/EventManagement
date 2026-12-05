import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { api } from "../api.js";
import EventCard from "../components/EventCard.jsx";

export default function Home() {
  const [events, setEvents] = useState(null);
  const [error, setError] = useState("");

  useEffect(() => {
    api("/api/events?pageSize=3").then((r) => setEvents(r.items)).catch((e) => setError(e.message));
  }, []);

  return (
    <>
      <section className="hero">
        <h1>Find it. Book it. Show up.</h1>
        <p>Browse upcoming events, grab a seat, or join the waitlist, all in one place.</p>
        <Link className="btn" to="/events">Browse events</Link>
      </section>
      <h2>Coming up</h2>
      {error && <p className="error">{error}</p>}
      {!events && !error && <p className="muted">Loading…</p>}
      {events && events.length === 0 && <p className="muted">No events published yet.</p>}
      <div className="grid">{events?.map((e) => <EventCard key={e.id} ev={e} />)}</div>
    </>
  );
}