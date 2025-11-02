import React, { useState, useEffect } from 'react';
import FormInput from '../common/FormInput';

const GenreForm = ({ onSubmit, onCancel, initialData }) => {
  const [genreName, setGenreName] = useState('');
  const [error, setError] = useState('');

  useEffect(() => {
    if (initialData) {
      setGenreName(initialData.genreName || '');
    }
  }, [initialData]);

  const handleSubmit = (e) => {
    e.preventDefault();
    setError('');
    
    if (!genreName.trim()) {
      setError('El nombre del género es obligatorio');
      return;
    }
    
    onSubmit(genreName);
    setGenreName('');
  };

  return (
    <form onSubmit={handleSubmit} className="form-container" style={{ margin: '0 auto 2rem auto' }}>
      <h4>{initialData ? 'Editar' : 'Nuevo'} Género</h4>
      {error && <p className="error-message">{error}</p>}
      <FormInput
        label="Nombre del Género"
        type="text"
        name="genreName"
        value={genreName}
        onChange={(e) => setGenreName(e.target.value)}
      />
      <div style={{ display: 'flex', gap: '1rem' }}>
        <button type="button" onClick={onCancel} className="btn-secondary">
          Cancelar
        </button>
        <button type="submit">Guardar</button>
      </div>
    </form>
  );
};

export default GenreForm;