// Maps each workflow status to a clear color-coded badge.
export default function StatusBadge({ status }) {
  const badgeClass =
    status === 'Resolved'
      ? 'badge badge-resolved'
      : status === 'In Progress'
      ? 'badge badge-progress'
      : 'badge badge-pending';

  return <span className={badgeClass}>{status}</span>;
}
