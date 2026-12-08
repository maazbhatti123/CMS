// The server stores times in UTC but sends them without a "Z",
// so we add it here before converting to the viewer's local time.
export function toLocalTime(value) {
  const text = String(value);
  const hasZone = /(Z|[+-]\d{2}:\d{2})$/i.test(text);
  return new Date(hasZone ? text : `${text}Z`).toLocaleString();
}
