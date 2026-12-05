// The API returns UTC times without a "Z", so add it before parsing.
export function toDate(s) {
  return new Date(/Z$|[+-]\d\d:\d\d$/.test(s) ? s : s + "Z");
}
export function fmt(s) {
  return toDate(s).toLocaleString("en-IN", { dateStyle: "medium", timeStyle: "short" });
}
// Value for <input type="datetime-local"> in the user's local time.
export function toLocalInput(s) {
  const d = toDate(s);
  const p = (n) => String(n).padStart(2, "0");
  return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())}T${p(d.getHours())}:${p(d.getMinutes())}`;
}