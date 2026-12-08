import { useState } from 'react';
import axiosClient from '../api/axiosClient';

const MAX_COMMENT = 1000;

// A small box where an admin writes a comment on a complaint (any status).
export default function AddCommentBox({ complaintId, onAdded }) {
  const [text, setText] = useState('');
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');

  const handleAdd = async () => {
    const trimmed = text.trim();
    if (!trimmed) {
      setError('Please write a comment first.');
      return;
    }

    setError('');
    setSaving(true);
    try {
      await axiosClient.post(`/complaints/${complaintId}/comments`, { text: trimmed });
      setText('');
      onAdded();
    } catch (err) {
      setError(err.response?.data?.message || 'Could not add the comment.');
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="form-group" style={{ marginTop: '1rem' }}>
      <label htmlFor="admin-comment">Add a comment</label>
      <textarea
        id="admin-comment"
        rows={3}
        maxLength={MAX_COMMENT}
        value={text}
        onChange={(e) => setText(e.target.value)}
        placeholder="Write an update for this complaint..."
      />
      <div className={`char-counter ${text.length >= MAX_COMMENT ? 'limit' : ''}`}>
        {text.length}/{MAX_COMMENT}
      </div>
      {error && <div className="alert-error">{error}</div>}
      <button type="button" className="btn btn-primary" disabled={saving} onClick={handleAdd}>
        {saving ? 'Adding...' : 'Add Comment'}
      </button>
    </div>
  );
}
