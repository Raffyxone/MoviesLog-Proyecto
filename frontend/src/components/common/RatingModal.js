import React, { useState } from 'react';
import './RatingModal.css';

const RatingModal = ({ movieTitle, onSubmit, onCancel }) => {
  const [rating, setRating] = useState(5);

  const handleSubmit = (e) => {
    e.preventDefault();
    onSubmit(rating);
  };

  return (
    <div className="modal-backdrop">
      <div className="modal-content">
        <h4>Califica esta película</h4>
        <h3>{movieTitle}</h3>
        
        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label htmlFor="rating">Calificación (1-10)</label>
            <div className="rating-input">
              <span>1</span>
              <input
                type="range"
                id="rating"
                name="rating"
                min="1"
                max="10"
                value={rating}
                onChange={(e) => setRating(parseInt(e.target.value, 10))}
              />
              <span>10</span>
            </div>
            <div className="rating-display">{rating}</div>
          </div>
          
          <div className="modal-actions">
            <button type="button" onClick={onCancel} className="btn-secondary">
              Cancelar
            </button>
            <button type="submit">Guardar en Historial</button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default RatingModal;