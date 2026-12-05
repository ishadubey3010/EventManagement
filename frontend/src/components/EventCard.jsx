import { Link } from "react-router-dom";
import { fmt } from "../format.js";

export default function EventCard({ ev }) {
  const seatsLeft = Math.max(ev.capacity - ev.confirmedCount, 0);
  return (
    <Link to={`/events/${ev.id}`} className="card event-card">
      <span className="tag">{ev.categoryName}</span>
      <h3>{ev.title}</h3>
      <p className="muted">{fmt(ev.startDate)} · {ev.venue}</p>
      <p className={seatsLeft ? "seats" : "seats full"}>
        {seatsLeft ? `${seatsLeft} seats left` : "Full: join the waitlist"}
      </p>
    </Link>
  );
}