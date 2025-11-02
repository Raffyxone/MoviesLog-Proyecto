import React, { useState, useEffect } from 'react';
import { getHistoryByUser } from '../services/historyService';
import { useAuth } from '../hooks/useAuth';
import MovieCard from '../components/MovieCard';
import LoadingSpinner from '../components/common/LoadingSpinner';

const RatingDisplay = ({ rating }) => (
  <div style={{ fontSize: '1.2rem', color: '#f0ad4e', fontWeight: 'bold' }}>
    ★ {rating}/10
  </div>
);

const MyHistory = () => {
  const [history, setHistory] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  
  const { user } = useAuth();

  useEffect(() => {
    const fetchHistory = async () => {
      if (!user) return;
      setLoading(true);
      setError('');
      try {
        const response = await getHistoryByUser(user.id);
        setHistory(response.data);
      } catch (err) {
        setError('Error al cargar tu historial.');
        console.error(err);
      } finally {
        setLoading(false);
      }
    };

    fetchHistory();
  }, [user]);

  return (
    <div>
      <h2>Mi Historial de Vistas</h2>

      {loading && <LoadingSpinner />}
      {error && <p className="api-error">{error}</p>}
      
      {!loading && history.length === 0 && <p>Aún no has marcado ninguna película como vista.</p>}

      <div className="movie-grid">
        {history.map((item) => (
          <MovieCard key={item.id} movie={item}>
            {/* Aquí mostramos la calificación en lugar de un botón */}
            <RatingDisplay rating={item.rating} />
          </MovieCard>
        ))}
      </div>
    </div>
  );
};

export default MyHistory;