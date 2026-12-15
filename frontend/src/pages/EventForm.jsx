import { useEffect, useState } from "react";
import { Link, useNavigate, useParams } from "react-router-dom";
import { api } from "../api.js";
import { useAuth } from "../auth.jsx";
import { toLocalInput } from "../format.js";

const EMPTY = { title: "", description: "", venue: "", categoryId: "1", startDate: "", endDate: "", capacity: 50 };

export default function EventForm() {
  const { id } = useParams();
  const editing = !!id;
  const { hasRole } = useAuth();
  const navigate = useNavigate();
  const [categories, setCategories] = useState([]);
  const [form, setForm] = useState(EMPTY);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    api("/api/categories").then(setCategories).catch(() => {});
  }, []);

  useEffect(() => {
    if (!editing) return;
    api(`/api/events/${id}`)
      .then((e) =>
        setForm({
          title: e.title,
          description: e.description,
          venue: e.venue,
          categoryId: String(e.categoryId),
          startDate: toLocalInput(e.startDate),
          endDate: toLocalInput(e.endDate),
          capacity: e.capacity,
        })
      )
      .catch((err) => setError(err.message));
  }, [id]);

  if (!hasRole("Admin", "Organiser")) return <p className="error">Only organisers and admins can manage events.</p>;

  const set = (k) => (e) => setForm({ ...form, [k]: e.target.value });

  async function submit(e) {
    e.preventDefault();
    setBusy(true);
    setError("");
    try {
      const body = {
        title: form.title,
        description: form.description,
        venue: form.venue,
        startDate: new Date(form.startDate).toISOString(),
        endDate: new Date(form.endDate).toISOString(),
        capacity: Number(form.capacity),
        categoryId: Number(form.categoryId),
      };
      if (editing) await api(`/api/events/${id}`, { method: "PUT", body });
      else await api("/api/events", { method: "POST", body });
      navigate("/manage");
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  }

  return (
    <>
      <h1>{editing ? "Edit event" : "New event"}</h1>
      <form className="stack wide" onSubmit={submit}>
        <label>Title<input value={form.title} onChange={set("title")} required maxLength={200} /></label>
        <label>Description<textarea rows={4} value={form.description} onChange={set("description")} /></label>
        <label>Venue<input value={form.venue} onChange={set("venue")} required maxLength={200} /></label>
        <div className="two">
          <label>Category
            <select value={form.categoryId} onChange={set("categoryId")}>
              {categories.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
            </select>
          </label>
          <label>Capacity
            <input type="number" min={1} value={form.capacity} onChange={set("capacity")} required />
          </label>
        </div>
        <div className="two">
          <label>Starts<input type="datetime-local" value={form.startDate} onChange={set("startDate")} required /></label>
          <label>Ends<input type="datetime-local" value={form.endDate} onChange={set("endDate")} required /></label>
        </div>
        {error && <p className="error">{error}</p>}
        <div className="actions">
          <button className="btn" disabled={busy}>{busy ? "Saving…" : editing ? "Save changes" : "Create draft"}</button>
          <Link className="btn ghost" to="/manage">Back</Link>
        </div>
        {!editing && <p className="muted">New events start as drafts. Publish them from the Manage page.</p>}
      </form>
    </>
  );
}