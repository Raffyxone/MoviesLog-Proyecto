import React, { useState, useEffect } from 'react';
import { getWatchlistByUser, removeMovieFromWatchlist } from '../services/watchlistService';
import { addMovieToHistory } from '../services/historyService';
import { useAuth } from '../hooks/useAuth';
import MovieCard from '../components/MovieCard';
import LoadingSpinner from '../components/common/LoadingSpinner';
import RatingModal from '../components/common/RatingModal';

const MyWatchlist = () => {
  const [watchlist, setWatchlist] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedMovie, setSelectedMovie] = useState(null);

  const { user } = useAuth();

  const fetchWatchlist = async () => {
    if (!user) return;
    setLoading(true);
    setError('');
    try {
      const response = await getWatchlistByUser(user.id);
      setWatchlist(response.data);
    } catch (err) {
      setError('Error al cargar tu lista de pendientes.');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchWatchlist();
  }, [user]); 

  const handleOpenModal = (watchlistId, movieId, movieTitle) => {
    setSelectedMovie({ watchlistId, movieId, movieTitle });
    setIsModalOpen(true);
  };

  const handleCloseModal = () => {
    setIsModalOpen(false);
    setSelectedMovie(null);
  };

  const handleSubmitRating = async (rating) => {
    if (!selectedMovie || !user) return;

    try {
      await addMovieToHistory(user.id, selectedMovie.movieId, rating);

      alert('Película movida al historial con tu calificación.');
      fetchWatchlist();
      
    } catch (err) {
      const errorMsg = err.response?.data?.message || 'Error al mover la película.';
      alert(errorMsg);
    } finally {
      handleCloseModal();
    }
  };
    
  const handleRemove = async (watchlistId) => {
    if (window.confirm("¿Seguro que quieres eliminar esta película de tu lista?")) {
      try {
        await removeMovieFromWatchlist(watchlistId);
        alert('Película eliminada de tu lista.');
        fetchWatchlist();
      } catch (err) {
        alert('Error al eliminar la película.');
      }
    }
  };


  return (
    <div>
      <h2>Mi Lista de Pendientes</h2>

      {loading && <LoadingSpinner />}
      {error && <p className="api-error">{error}</p>}
      
      {!loading && watchlist.length === 0 && <p>Aún no tienes películas en tu lista. ¡Explora el catálogo!</p>}

      <div className="movie-grid">
        {watchlist.map((item) => (
          <MovieCard key={item.id} movie={item}>
            <button 
              onClick={() => handleOpenModal(item.id, item.movieId, item.movieTitle)}
              style={{ marginBottom: '0.5rem' }}
            >
              Marcar como Vista
            </button>
            <button 
              onClick={() => handleRemove(item.id)}
              className="btn-secondary"
            >
              Eliminar
            </button>
          </MovieCard>
        ))}
      </div>

      {isModalOpen && (
        <RatingModal
          movieTitle={selectedMovie.movieTitle}
          onCancel={handleCloseModal}
          onSubmit={handleSubmitRating}
        />
      )}
    </div>
  );
};

export default MyWatchlist;