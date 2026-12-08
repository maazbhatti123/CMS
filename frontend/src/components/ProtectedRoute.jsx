import { Navigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

// Blocks unauthenticated users and enforces role separation (Admin cannot open User pages and vice versa).
export default function ProtectedRoute({ allowedRoles, children }) {
  const { user, loading } = useAuth();

  if (loading) {
    return (
      <div className="container">
        <div className="card">Checking your session...</div>
      </div>
    );
  }

  if (!user) {
    return <Navigate to="/login" replace />;
  }

  if (allowedRoles && !allowedRoles.includes(user.role)) {
    const fallbackPath = user.role === 'Admin' ? '/admin/complaints' : '/my-complaints';
    return <Navigate to={fallbackPath} replace />;
  }

  return children;
}
