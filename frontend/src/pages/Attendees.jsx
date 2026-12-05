import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { api } from "../api.js";
import { fmt } from "../format.js";

export default function Attendees() {
  const { id } = useParams();
  const [rows, setRows] = useState(null);
  const [error, setError] = useState("");

  useEffect(() => {
    api(`/api/events/${id}/bookings`).then(setRows).catch((e) => setError(e.message));
  }, [id]);

  return (
    <>
      <div className="row">
        <h1>Attendees</h1>
        <Link className="btn ghost" to="/manage">Back</Link>
      </div>
      {error && <p className="error">{error}</p>}
      {!rows && !error && <p className="muted">Loading…</p>}
      {rows && rows.length === 0 && <p className="muted">No bookings yet.</p>}
      {rows && rows.length > 0 && (
        <div className="card table-wrap">
          <table>
            <thead>
              <tr><th>#</th><th>Name</th><th>Email</th><th>Status</th><th>Booked at</th></tr>
            </thead>
            <tbody>
              {rows.map((r, i) => (
                <tr key={r.bookingId}>
                  <td>{i + 1}</td>
                  <td>{r.fullName}</td>
                  <td>{r.email}</td>
                  <td><span className={`badge ${r.status}`}>{r.status}</span></td>
                  <td>{fmt(r.bookedAt)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </>
  );
}