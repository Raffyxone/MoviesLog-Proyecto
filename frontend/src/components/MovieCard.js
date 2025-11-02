import React from 'react';
import './MovieCard.css';

const MovieCard = ({ movie, children }) => {
  const defaultPoster = 'https://via.placeholder.com/300x450.png?text=No+Image';

  const title = movie.title || movie.movieTitle;
  const poster = movie.posterLink || defaultPoster;
  const trailerLink = movie.trailerLink;
  const synopsis = movie.synopsis || "No hay sinopsis disponible.";

  return (
    <div className="movie-card">
      <img
        src={poster}
        alt={title}
        className="movie-card-poster"
      />
      <div className="movie-card-body">
        <h3 className="movie-card-title">
          {title}
        </h3>
        <p className="movie-card-info">
          {movie.releaseYear && <span>{movie.releaseYear} • </span>}
          <span>{movie.genreName}</span>
        </p>

        <p className="movie-card-synopsis">
          {synopsis}
        </p>
        
        <div className="movie-card-actions">
          {trailerLink && (
            <a 
              href={trailerLink} 
              target="_blank" 
              rel="noopener noreferrer" 
              className="btn-trailer"
            >
              Ver Tráiler
            </a>
          )}
          {children}
        </div>
      </div>
    </div>
  );
};

export default MovieCard;