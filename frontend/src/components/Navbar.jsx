import { NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

// Displays navigation links matching the current user's role.
export default function Navbar() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  if (!user) {
    return null;
  }

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <header className="navbar">
      <div className="nav-left">
        <span className="brand">CivicDesk</span>

        {user.role === 'User' && (
          <>
            <NavLink to="/my-complaints" className={({ isActive }) => `nav-link ${isActive ? 'active' : ''}`}>
              My Complaints
            </NavLink>
            <NavLink to="/submit-complaint" className={({ isActive }) => `nav-link ${isActive ? 'active' : ''}`}>
              Submit Complaint
            </NavLink>
          </>
        )}

        {user.role === 'Admin' && (
          <NavLink to="/admin/complaints" className={({ isActive }) => `nav-link ${isActive ? 'active' : ''}`}>
            All Complaints
          </NavLink>
        )}
      </div>

      <div className="nav-right">
        <span className="muted">{user.fullName}</span>
        <span className="badge badge-role">{user.role}</span>
        <button type="button" className="btn btn-secondary" onClick={handleLogout}>
          Logout
        </button>
      </div>
    </header>
  );
}
