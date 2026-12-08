import { useEffect, useState } from 'react';
import axiosClient from '../api/axiosClient';
import { toLocalTime } from '../utils/formatDate';

// Shows one complaint's history (submitted, comments, status changes), oldest first.
// Change reloadKey to make it fetch the latest history again.
export default function ComplaintTimeline({ complaintId, reloadKey = 0 }) {
  const [entries, setEntries] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let active = true;
    setError('');

    axiosClient
      .get(`/complaints/${complaintId}/timeline`)
      .then((res) => {
        if (active) setEntries(res.data);
      })
      .catch((err) => {
        if (active) setError(err.response?.data?.message || 'Could not load the history.');
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, [complaintId, reloadKey]);

  if (loading) return <p className="muted">Loading history...</p>;
  if (error) return <div className="alert-error">{error}</div>;
  if (entries.length === 0) return <p className="muted">No history yet.</p>;

  return (
    <div className="table-wrapper">
      <table>
        <thead>
          <tr>
            <th>When</th>
            <th>Action</th>
            <th>Done by</th>
            <th>Details</th>
          </tr>
        </thead>
        <tbody>
          {entries.map((e) => (
            <tr key={e.id}>
              <td>{toLocalTime(e.actionDate)}</td>
              <td>{e.actionType}</td>
              <td>{e.actionBy}</td>
              <td style={{ whiteSpace: 'pre-wrap' }}>{e.details}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
