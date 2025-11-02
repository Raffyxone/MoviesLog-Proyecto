import React, { useState, useEffect } from 'react';
import { getAllMovies } from '../services/movieService';
import { addMovieToWatchlist } from '../services/watchlistService';
import { getAllGenres } from '../services/genreService';
import { useAuth } from '../hooks/useAuth';
import MovieCard from '../components/MovieCard';
import LoadingSpinner from '../components/common/LoadingSpinner';

const Home = () => {
  const [movies, setMovies] = useState([]);
  const [genres, setGenres] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  
  const [titleFilter, setTitleFilter] = useState('');
  const [genreFilter, setGenreFilter] = useState('');

  const { user, isAuthenticated } = useAuth();

  const fetchMovies = async (title, genreId) => {
    setLoading(true);
    setError('');
    try {
      const response = await getAllMovies(title, genreId || null);
      setMovies(response.data);
    } catch (err) {
      setError('Error al cargar las películas.');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const fetchGenres = async () => {
    try {
      const response = await getAllGenres();
      setGenres(response.data);
    } catch (err) {
      console.error('Error al cargar géneros:', err);
    }
  };

  useEffect(() => {
    fetchMovies();
    fetchGenres();
  }, []);

  const handleFilter = () => {
    const genreId = genreFilter ? parseInt(genreFilter, 10) : null;
    fetchMovies(titleFilter, genreId);
  };
  
  const handleAddToWatchlist = async (movieId) => {
    if (!isAuthenticated) {
      alert('Debes iniciar sesión para añadir películas a tu lista.');
      return;
    }
    
    try {
      await addMovieToWatchlist(user.id, movieId);
      alert('Película añadida a tu lista de pendientes.');
    } catch (err) {
      const errorMsg = err.response?.data?.message || 'Error al añadir la película.';
      alert(errorMsg); 
    }
  };


  return (
    <div>
      <h2>Catálogo de Películas</h2>

      {/* Barra de Búsqueda y Filtrado */}
      <div className="filter-bar">
        <input
          type="text"
          placeholder="Buscar por título..."
          value={titleFilter}
          onChange={(e) => setTitleFilter(e.target.value)}
        />
        <select value={genreFilter} onChange={(e) => setGenreFilter(e.target.value)}>
          <option value="">Todos los géneros</option>
          {genres.map((genre) => (
            <option key={genre.id} value={genre.id}>
              {genre.genreName}
            </option>
          ))}
        </select>
        <button onClick={handleFilter}>Filtrar</button>
      </div>

      {/* Muestra de Películas */}
      {loading && <LoadingSpinner />}
      {error && <p className="api-error">{error}</p>}
      
      {!loading && movies.length === 0 && <p>No se encontraron películas.</p>}

      <div className="movie-grid">
        {movies.map((movie) => (
          <MovieCard key={movie.id} movie={movie}>
            {/* 'children' del MovieCard: Botón de acción */}
            <button 
              onClick={() => handleAddToWatchlist(movie.id)} 
              disabled={!isAuthenticated}
            >
              Añadir a Pendientes
            </button>
          </MovieCard>
        ))}
      </div>
    </div>
  );
};

export default Home;