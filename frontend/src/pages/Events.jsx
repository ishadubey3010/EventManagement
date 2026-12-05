import { useEffect, useState } from "react";
import { api } from "../api.js";
import EventCard from "../components/EventCard.jsx";

const PAGE_SIZE = 9;

export default function Events() {
  const [categories, setCategories] = useState([]);
  const [draft, setDraft] = useState("");
  const [search, setSearch] = useState("");
  const [categoryId, setCategoryId] = useState("");
  const [page, setPage] = useState(1);
  const [data, setData] = useState(null);
  const [error, setError] = useState("");

  useEffect(() => {
    api("/api/categories").then(setCategories).catch(() => {});
  }, []);

  useEffect(() => {
    const params = new URLSearchParams({ page, pageSize: PAGE_SIZE });
    if (search) params.set("search", search);
    if (categoryId) params.set("categoryId", categoryId);
    setError("");
    api(`/api/events?${params}`).then(setData).catch((e) => setError(e.message));
  }, [search, categoryId, page]);

  function submit(e) {
    e.preventDefault();
    setPage(1);
    setSearch(draft.trim());
  }

  const totalPages = data ? Math.max(Math.ceil(data.total / PAGE_SIZE), 1) : 1;

  return (
    <>
      <h1>Events</h1>
      <form className="toolbar" onSubmit={submit}>
        <input placeholder="Search by title or venue" value={draft} onChange={(e) => setDraft(e.target.value)} />
        <select value={categoryId} onChange={(e) => { setPage(1); setCategoryId(e.target.value); }}>
          <option value="">All categories</option>
          {categories.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
        </select>
        <button className="btn">Search</button>
      </form>
      {error && <p className="error">{error}</p>}
      {!data && !error && <p className="muted">Loading…</p>}
      {data && data.items.length === 0 && <p className="muted">No events match your search.</p>}
      <div className="grid">{data?.items.map((e) => <EventCard key={e.id} ev={e} />)}</div>
      {data && totalPages > 1 && (
        <div className="pager">
          <button className="btn ghost" disabled={page <= 1} onClick={() => setPage(page - 1)}>Previous</button>
          <span>Page {page} of {totalPages}</span>
          <button className="btn ghost" disabled={page >= totalPages} onClick={() => setPage(page + 1)}>Next</button>
        </div>
      )}
    </>
  );
}