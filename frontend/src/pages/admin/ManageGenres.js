import React, { useState, useEffect } from 'react';
import { getAllGenres, createGenre, deleteGenre } from '../../services/genreService';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import GenreForm from '../../components/admin/GenreForm';

const adminTableStyles = {
  width: '100%',
  borderCollapse: 'collapse',
  marginTop: '2rem',
  backgroundColor: '#fff',
  boxShadow: '0 4px 12px rgba(0, 0, 0, 0.05)',
};
const thTdStyles = {
  border: '1px solid #ddd',
  padding: '12px',
  textAlign: 'left',
};
const thStyles = {
  ...thTdStyles,
  backgroundColor: '#f8f9fa',
  fontWeight: 'bold',
};
const actionButtonStyles = {
  width: 'auto',
  padding: '0.5rem 1rem',
  fontSize: '0.9rem',
  marginRight: '0.5rem',
};

const ManageGenres = () => {
  const [genres, setGenres] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [showForm, setShowForm] = useState(false);
  const [apiError, setApiError] = useState('');

  const fetchGenres = async () => {
    setLoading(true);
    setError('');
    try {
      const response = await getAllGenres();
      setGenres(response.data);
    } catch (err) {
      setError('Error al cargar géneros.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchGenres();
  }, []);

  const handleCreate = async (genreName) => {
    setApiError('');
    try {
      await createGenre(genreName);
      setShowForm(false);
      fetchGenres();
    } catch (err) {
      const msg = err.response?.data?.message || 'Error al crear el género.';
      setApiError(msg);
    }
  };
  
  const handleDelete = async (id) => {
    if (window.confirm("¿Seguro que quieres eliminar este género? (Esto podría afectar a las películas asociadas)")) {
      try {
        await deleteGenre(id);
        fetchGenres();
      } catch (err) {
        const msg = err.response?.data?.message || 'Error al eliminar el género.';
        alert(msg);
      }
    }
  };

  return (
    <div>
      <h2>Gestionar Géneros</h2>
      
      {!showForm ? (
        <button onClick={() => setShowForm(true)} style={{ width: 'auto', padding: '0.75rem 1.5rem' }}>
          + Añadir Nuevo Género
        </button>
      ) : (
        <GenreForm
          onSubmit={handleCreate}
          onCancel={() => { setShowForm(false); setApiError(''); }}
        />
      )}
      
      {apiError && <p className="api-error" style={{ maxWidth: '500px', margin: '1rem auto' }}>{apiError}</p>}

      {loading && <LoadingSpinner />}
      {error && <p className="api-error">{error}</p>}
      
      <table style={adminTableStyles}>
        <thead>
          <tr>
            <th style={thStyles}>ID</th>
            <th style={thStyles}>Nombre</th>
            <th style={thStyles}>Acciones</th>
          </tr>
        </thead>
        <tbody>
          {!loading && genres.map((genre) => (
            <tr key={genre.id}>
              <td style={thTdStyles}>{genre.id}</td>
              <td style={thTdStyles}>{genre.genreName}</td>
              <td style={thTdStyles}>
                {/* <button style={actionButtonStyles}>Editar</button> */}
                <button 
                  onClick={() => handleDelete(genre.id)}
                  style={{...actionButtonStyles, background: '#dc3545'}}
                >
                  Eliminar
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};

export default ManageGenres;