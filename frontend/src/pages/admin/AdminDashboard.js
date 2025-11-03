import React from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../../hooks/useAuth';

const dashboardStyles = {
  padding: '2rem',
  textAlign: 'center',
};

const linkCardStyles = {
  display: 'inline-block',
  padding: '2rem',
  margin: '1rem',
  backgroundColor: '#fff',
  color: '#333',
  textDecoration: 'none',
  borderRadius: '8px',
  boxShadow: '0 4px 12px rgba(0, 0, 0, 0.05)',
  minWidth: '200px',
  transition: 'all 0.3s ease',
};

const AdminDashboard = () => {
  const { user } = useAuth();

  return (
    <div style={dashboardStyles}>
      <h2>Panel de Administración</h2>
      <p style={{ fontSize: '1.2rem' }}>
        Bienvenido, <strong>{user.username}</strong>.
      </p>
      <p>Selecciona una opción para gestionar el contenido de MoviesLog.</p>
      
      <div>
        <Link to="/admin/movies" style={linkCardStyles} className="admin-link-card">
          <h3>Gestionar Películas</h3>
          <p>Añadir, editar o eliminar películas del catálogo.</p>
        </Link>
        <Link to="/admin/genres" style={linkCardStyles} className="admin-link-card">
          <h3>Gestionar Géneros</h3>
          <p>Añadir o eliminar géneros.</p>
        </Link>
        <Link to="/admin/users" style={linkCardStyles} className="admin-link-card">
          <h3>Crear Administradores</h3>
          <p>Añadir nuevos usuarios administradores.</p>
        </Link>
      </div>
    </div>
  );
};

export default AdminDashboard;