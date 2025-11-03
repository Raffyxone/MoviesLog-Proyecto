import React, { useState, useEffect } from 'react';
import { getAllMovies, createMovie, updateMovie, deleteMovie } from '../../services/movieService';
import MovieForm from '../../components/admin/MovieForm';
import LoadingSpinner from '../../components/common/LoadingSpinner';

const adminTableStyles = {
  width: '100%',
  borderCollapse: 'collapse',
  marginTop: '2rem',
  backgroundColor: '#fff',
  boxShadow: '0 4px 12px rgba(0, 0, 0, 0.05)',
  fontSize: '0.9rem',
};
const thTdStyles = {
  border: '1px solid #ddd',
  padding: '10px',
  textAlign: 'left',
};
const thStyles = {
  ...thTdStyles,
  backgroundColor: '#f8f9fa',
  fontWeight: 'bold',
};
const actionButtonStyles = {
  width: 'auto',
  padding: '0.4rem 0.8rem',
  fontSize: '0.8rem',
  marginRight: '0.5rem',
};


const ManageMovies = () => {
  const [movies, setMovies] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [apiError, setApiError] = useState('');
  
  const [showForm, setShowForm] = useState(false);
  const [editingMovie, setEditingMovie] = useState(null);

  const fetchMovies = async () => {
    setLoading(true);
    setError('');
    try {
      const response = await getAllMovies(null, null);
      setMovies(response.data);
    } catch (err) {
      setError('Error al cargar películas.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchMovies();
  }, []);

  const handleShowCreateForm = () => {
    setEditingMovie(null);
    setShowForm(true);
    setApiError('');
  };

  const handleShowEditForm = (movie) => {
    setEditingMovie(movie);
    setShowForm(true);
    setApiError('');
  };

  const handleCancelForm = () => {
    setShowForm(false);
    setEditingMovie(null);
    setApiError('');
  };

  const handleSubmit = async (movieDto) => {
    setApiError('');
    try {
      if (editingMovie) {
        await updateMovie(movieDto); 
      } else {
        await createMovie(movieDto);
      }
      handleCancelForm();
      fetchMovies();     
    } catch (err) {
      const msg = err.response?.data?.message || 'Error al guardar la película.';
      setApiError(msg);
    }
  };

  const handleDelete = async (id) => {
    if (window.confirm("¿Seguro que quieres eliminar esta película?")) {
      try {
        await deleteMovie(id);
        fetchMovies();
      } catch (err) {
        const msg = err.response?.data?.message || 'Error al eliminar.';
        alert(msg);
      }
    }
  };


  return (
    <div>
      <h2>Gestionar Películas</h2>
      
      {!showForm ? (
        <button onClick={handleShowCreateForm} style={{ width: 'auto', padding: '0.75rem 1.5rem' }}>
          + Añadir Nueva Película
        </button>
      ) : (
        <MovieForm
          onSubmit={handleSubmit}
          onCancel={handleCancelForm}
          initialData={editingMovie}
          apiError={apiError}
        />
      )}
      
      {loading && <LoadingSpinner />}
      {error && <p className="api-error">{error}</p>}

      <table style={adminTableStyles}>
        <thead>
          <tr>
            <th style={thStyles}>ID</th>
            <th style={thStyles}>Póster</th>
            <th style={thStyles}>Título</th>
            <th style={thStyles}>Año</th>
            <th style={thStyles}>Género</th>
            <th style={thStyles}>Acciones</th>
          </tr>
        </thead>
        <tbody>
          {!loading && movies.map((movie) => (
            <tr key={movie.id}>
              <td style={thTdStyles}>{movie.id}</td>
              <td style={thTdStyles}>
                <img src={movie.posterLink} alt="" style={{ width: '40px', height: '60px', objectFit: 'cover' }} />
              </td>
              <td style={thTdStyles}>{movie.title}</td>
              <td style={thTdStyles}>{movie.releaseYear}</td>
              <td style={thTdStyles}>{movie.genreName}</td>
              <td style={thTdStyles}>
                <button 
                  onClick={() => handleShowEditForm(movie)}
                  style={actionButtonStyles}
                >
                  Editar
                </button>
                <button 
                  onClick={() => handleDelete(movie.id)}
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

export default ManageMovies;