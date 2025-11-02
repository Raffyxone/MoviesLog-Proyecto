import React from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../../hooks/useAuth';

const Navbar = () => {
  const { isAuthenticated, isAdmin, user, logout } = useAuth();

  return (
    <nav className="navbar">
      <Link to="/" className="navbar-brand">
        MoviesLog
      </Link>
      <div className="navbar-links">
        <Link to="/">Catálogo</Link>

        {isAuthenticated ? (
          <>
            <Link to="/my-watchlist">Mi Lista</Link>
            <Link to="/my-history">Mi Historial</Link>

            {isAdmin && (
              <>
                <Link to="/admin">Admin Panel</Link> 
              </>
            )}

            <span style={{ margin: '0 1rem' }}>Hola, {user.username}</span>
            <button onClick={logout}>Cerrar Sesión</button>
          </>
        ) : (
          <>
            <Link to="/login">Iniciar Sesión</Link>
            <Link to="/register">Registrarse</Link>
          </>
        )}
      </div>
    </nav>
  );
};

export default Navbar;