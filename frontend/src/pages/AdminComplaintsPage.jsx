import { useEffect, useState } from 'react';
import axiosClient from '../api/axiosClient';
import StatusBadge from '../components/StatusBadge';
import ComplaintTimeline from '../components/ComplaintTimeline';
import AddCommentBox from '../components/AddCommentBox';
import { toLocalTime } from '../utils/formatDate';

// Returns the single allowed next workflow step so the UI matches the server's strict transition rules.
function getNextStatus(currentStatus) {
  if (currentStatus === 'Pending') return 'In Progress';
  if (currentStatus === 'In Progress') return 'Resolved';
  return null;
}

// Screen 4 (Admin): View all complaints from all users, inspect details, and advance workflow status.
export default function AdminComplaintsPage() {
  const [complaints, setComplaints] = useState([]);
  const [selectedComplaint, setSelectedComplaint] = useState(null);
  const [statusFilter, setStatusFilter] = useState('All');
  const [loading, setLoading] = useState(true);
  const [updatingId, setUpdatingId] = useState(null);
  const [error, setError] = useState('');
  const [reloadKey, setReloadKey] = useState(0);

  const loadComplaints = async () => {
    setError('');
    setLoading(true);
    try {
      const res = await axiosClient.get('/complaints');
      setComplaints(res.data);
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to load complaints.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadComplaints();
  }, []);

  const handleStatusUpdate = async (complaint, nextStatus) => {
    setError('');
    setUpdatingId(complaint.id);
    try {
      const res = await axiosClient.patch(`/complaints/${complaint.id}/status`, {
        status: nextStatus
      });

      setComplaints((prev) =>
        prev.map((item) => (item.id === complaint.id ? res.data : item))
      );

      // Refresh the history so the new status change appears straight away.
      setReloadKey((k) => k + 1);

      if (selectedComplaint?.id === complaint.id) {
        setSelectedComplaint(res.data);
      }
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to update complaint status.');
    } finally {
      setUpdatingId(null);
    }
  };

  const filteredComplaints =
    statusFilter === 'All'
      ? complaints
      : complaints.filter((c) => c.status === statusFilter);

  return (
    <div className="container">
      <div className="page-header">
        <div>
          <h2 style={{ margin: 0 }}>All Complaints (Admin)</h2>
          <p className="muted" style={{ margin: '0.25rem 0 0' }}>
            Review submitted complaints and move them through Pending &rarr; In Progress &rarr; Resolved.
          </p>
        </div>

        <div style={{ minWidth: '180px' }}>
          <select
            aria-label="Filter by status"
            value={statusFilter}
            onChange={(e) => setStatusFilter(e.target.value)}
          >
            <option value="All">All Statuses</option>
            <option value="Pending">Pending</option>
            <option value="In Progress">In Progress</option>
            <option value="Resolved">Resolved</option>
          </select>
        </div>
      </div>

      {error && <div className="alert-error">{error}</div>}

      <div className="card">
        {loading ? (
          <p style={{ margin: 0 }}>Loading all complaints...</p>
        ) : filteredComplaints.length === 0 ? (
          <p style={{ margin: 0 }}>No complaints match the selected filter.</p>
        ) : (
          <div className="table-wrapper">
            <table>
              <thead>
                <tr>
                  <th>Ticket #</th>
                  <th>Subject</th>
                  <th>Submitted By</th>
                  <th>Date</th>
                  <th>Status</th>
                  <th>Action</th>
                </tr>
              </thead>
              <tbody>
                {filteredComplaints.map((c) => {
                  const nextStatus = getNextStatus(c.status);
                  return (
                    <tr key={c.id}>
                      <td className="ticket-number">{c.complaintNumber}</td>
                      <td>{c.subject}</td>
                      <td>
                        <div>{c.submittedByName}</div>
                        <div className="muted">{c.submittedByEmail}</div>
                      </td>
                      <td>{new Date(c.submissionDate).toLocaleDateString()}</td>
                      <td>
                        <StatusBadge status={c.status} />
                      </td>
                      <td>
                        <div style={{ display: 'flex', gap: '0.5rem' }}>
                          <button
                            type="button"
                            className="btn btn-secondary"
                            onClick={() => setSelectedComplaint(c)}
                          >
                            Details
                          </button>
                          {nextStatus && (
                            <button
                              type="button"
                              className="btn btn-primary"
                              disabled={updatingId === c.id}
                              onClick={() => handleStatusUpdate(c, nextStatus)}
                            >
                              {updatingId === c.id ? 'Updating...' : `Mark ${nextStatus}`}
                            </button>
                          )}
                        </div>
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {selectedComplaint && (
        <div className="modal-backdrop" onClick={() => setSelectedComplaint(null)}>
          <div className="modal-card" onClick={(e) => e.stopPropagation()}>
            <div className="complaint-item-top">
              <span className="ticket-number">{selectedComplaint.complaintNumber}</span>
              <StatusBadge status={selectedComplaint.status} />
            </div>

            <h3>{selectedComplaint.subject}</h3>
            <p style={{ whiteSpace: 'pre-wrap' }}>{selectedComplaint.description}</p>

            <hr style={{ border: 'none', borderTop: '1px solid var(--border)', margin: '1rem 0' }} />
            <p className="muted" style={{ margin: '0.2rem 0' }}>
              Submitted By: {selectedComplaint.submittedByName} ({selectedComplaint.submittedByEmail})
            </p>
            <p className="muted" style={{ margin: '0.2rem 0' }}>
              Submitted On: {toLocalTime(selectedComplaint.submissionDate)}
            </p>
            <p className="muted" style={{ margin: '0.2rem 0' }}>
              Last Updated: {toLocalTime(selectedComplaint.updatedAt)}
            </p>
            {selectedComplaint.statusUpdatedByName && (
              <p className="muted" style={{ margin: '0.2rem 0' }}>
                Updated By: {selectedComplaint.statusUpdatedByName}
              </p>
            )}

            <hr style={{ border: 'none', borderTop: '1px solid var(--border)', margin: '1rem 0' }} />
            <h4 style={{ margin: '0 0 0.5rem' }}>History</h4>
            <ComplaintTimeline complaintId={selectedComplaint.id} reloadKey={reloadKey} />
            <AddCommentBox
              complaintId={selectedComplaint.id}
              onAdded={() => setReloadKey((k) => k + 1)}
            />

            <div style={{ display: 'flex', justifyContent: 'flex-end', gap: '0.6rem', marginTop: '1.25rem' }}>
              {getNextStatus(selectedComplaint.status) && (
                <button
                  type="button"
                  className="btn btn-primary"
                  disabled={updatingId === selectedComplaint.id}
                  onClick={() =>
                    handleStatusUpdate(selectedComplaint, getNextStatus(selectedComplaint.status))
                  }
                >
                  {updatingId === selectedComplaint.id
                    ? 'Updating...'
                    : `Mark ${getNextStatus(selectedComplaint.status)}`}
                </button>
              )}
              <button
                type="button"
                className="btn btn-secondary"
                onClick={() => setSelectedComplaint(null)}
              >
                Close
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
