import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import axiosClient from '../api/axiosClient';
import StatusBadge from '../components/StatusBadge';
import ComplaintTimeline from '../components/ComplaintTimeline';
import { toLocalTime } from '../utils/formatDate';

// Screen 2 (User): Displays only the logged-in user's complaints with a detail modal.
export default function MyComplaintsPage() {
  const [complaints, setComplaints] = useState([]);
  const [selectedComplaint, setSelectedComplaint] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let active = true;

    axiosClient
      .get('/complaints/mine')
      .then((res) => {
        if (active) setComplaints(res.data);
      })
      .catch((err) => {
        if (active) setError(err.response?.data?.message || 'Failed to load your complaints.');
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, []);

  const handleOpenDetail = async (id) => {
    try {
      const res = await axiosClient.get(`/complaints/${id}`);
      setSelectedComplaint(res.data);
    } catch (err) {
      setError(err.response?.data?.message || 'Could not load complaint details.');
    }
  };

  return (
    <div className="container">
      <div className="page-header">
        <div>
          <h2 style={{ margin: 0 }}>My Complaints</h2>
          <p className="muted" style={{ margin: '0.25rem 0 0' }}>
            Track the status of complaints you have submitted.
          </p>
        </div>
        <Link to="/submit-complaint" className="btn btn-primary">
          + Submit Complaint
        </Link>
      </div>

      {error && <div className="alert-error">{error}</div>}

      {loading ? (
        <div className="card">Loading your complaints...</div>
      ) : complaints.length === 0 ? (
        <div className="card">
          <p style={{ marginTop: 0 }}>You have not submitted any complaints yet.</p>
          <Link to="/submit-complaint" className="btn btn-primary">
            Submit Your First Complaint
          </Link>
        </div>
      ) : (
        <div className="complaint-list">
          {complaints.map((c) => (
            <div key={c.id} className="complaint-item" onClick={() => handleOpenDetail(c.id)}>
              <div className="complaint-item-top">
                <span className="ticket-number">{c.complaintNumber}</span>
                <StatusBadge status={c.status} />
              </div>
              <h3 style={{ margin: '0.25rem 0' }}>{c.subject}</h3>
              <p className="muted" style={{ margin: 0 }}>
                Submitted on {toLocalTime(c.submissionDate)}
              </p>
            </div>
          ))}
        </div>
      )}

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
              Submitted: {toLocalTime(selectedComplaint.submissionDate)}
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
            <ComplaintTimeline complaintId={selectedComplaint.id} />

            <div style={{ marginTop: '1.25rem', textAlign: 'right' }}>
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
