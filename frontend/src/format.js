// The API returns UTC times without a "Z", so add it before parsing.
export function toDate(s) {
  return new Date(/Z$|[+-]\d\d:\d\d$/.test(s) ? s : s + "Z");
}
export function fmt(s) {
  return toDate(s).toLocaleString("en-IN", { dateStyle: "medium", timeStyle: "short" });
}