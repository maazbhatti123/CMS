import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import axiosClient from '../api/axiosClient';

const MAX_SUBJECT = 150;
const MAX_DESCRIPTION = 2000;

// Screen 3 (User): Complaint submission form with live character counters and client/server validation.
export default function SubmitComplaintPage() {
  const navigate = useNavigate();

  const [subject, setSubject] = useState('');
  const [description, setDescription] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');

    const trimmedSubject = subject.trim();
    const trimmedDescription = description.trim();

    if (!trimmedSubject) {
      setError('Subject is required.');
      return;
    }
    if (trimmedSubject.length > MAX_SUBJECT) {
      setError(`Subject cannot exceed ${MAX_SUBJECT} characters.`);
      return;
    }
    if (!trimmedDescription) {
      setError('Description is required.');
      return;
    }
    if (trimmedDescription.length > MAX_DESCRIPTION) {
      setError(`Description cannot exceed ${MAX_DESCRIPTION} characters.`);
      return;
    }

    setSubmitting(true);
    try {
      await axiosClient.post('/complaints', {
        subject: trimmedSubject,
        description: trimmedDescription
      });
      navigate('/my-complaints');
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to submit complaint.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="container">
      <div className="card" style={{ maxWidth: '680px', margin: '0 auto' }}>
        <h2 style={{ marginTop: 0 }}>Submit a New Complaint</h2>
        <p className="muted">
          A unique complaint number (CMP-YYYY-XXXX) will be assigned automatically.
        </p>

        {error && <div className="alert-error">{error}</div>}

        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label htmlFor="subject">Subject</label>
            <input
              id="subject"
              type="text"
              maxLength={MAX_SUBJECT}
              value={subject}
              onChange={(e) => setSubject(e.target.value)}
              placeholder="Brief summary of the issue"
              required
            />
            <div className={`char-counter ${subject.length >= MAX_SUBJECT ? 'limit' : ''}`}>
              {subject.length} / {MAX_SUBJECT}
            </div>
          </div>

          <div className="form-group">
            <label htmlFor="description">Description</label>
            <textarea
              id="description"
              rows={6}
              maxLength={MAX_DESCRIPTION}
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              placeholder="Describe what happened, where, and any helpful details..."
              required
            />
            <div className={`char-counter ${description.length >= MAX_DESCRIPTION ? 'limit' : ''}`}>
              {description.length} / {MAX_DESCRIPTION}
            </div>
          </div>

          <div style={{ display: 'flex', gap: '0.75rem' }}>
            <button type="submit" className="btn btn-primary" disabled={submitting}>
              {submitting ? 'Submitting...' : 'Submit Complaint'}
            </button>
            <button
              type="button"
              className="btn btn-secondary"
              onClick={() => navigate('/my-complaints')}
            >
              Cancel
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
