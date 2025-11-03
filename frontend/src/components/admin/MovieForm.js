import React, { useState, useEffect } from 'react';
import FormInput from '../common/FormInput';
import { getAllGenres } from '../../services/genreService';

const MovieForm = ({ onSubmit, onCancel, initialData, apiError }) => {
  const [formData, setFormData] = useState({
    title: '',
    releaseYear: new Date().getFullYear(),
    director: '',
    synopsis: '',
    posterLink: '',
    trailerLink: '',
    genreId: '',
  });
  const [genres, setGenres] = useState([]);
  const [formErrors, setFormErrors] = useState({});
  
  useEffect(() => {
    const fetchGenres = async () => {
      try {
        const response = await getAllGenres();
        setGenres(response.data);
        if (!initialData && response.data.length > 0) {
          setFormData(prev => ({ ...prev, genreId: response.data[0].id }));
        }
      } catch (err) {
        console.error("Error cargando géneros para el formulario", err);
      }
    };
    fetchGenres();
  }, [initialData]);

  useEffect(() => {
    if (initialData) {
      setFormData({
        id: initialData.id || null, 
        title: initialData.title || '',
        releaseYear: initialData.releaseYear || 2000,
        director: initialData.director || '',
        synopsis: initialData.synopsis || '',
        posterLink: initialData.posterLink || '',
        trailerLink: initialData.trailerLink || '',
        genreId: initialData.genreId || '',
      });
    }
  }, [initialData]);

  const onChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: value }));
    if (formErrors[name]) {
      setFormErrors(prev => ({ ...prev, [name]: null }));
    }
  };
  
  const validate = () => {
    const errors = {};
    if (!formData.title.trim()) errors.title = 'El título es obligatorio';
    if (!formData.director.trim()) errors.director = 'El director es obligatorio';
    if (formData.releaseYear < 1888) errors.releaseYear = 'El año no es válido';
    if (!formData.genreId) errors.genreId = 'Debes seleccionar un género';
    
    setFormErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    if (!validate()) {
      return;
    }
    onSubmit(formData);
  };

  const isEditing = !!initialData;

  return (
    <div className="form-container" style={{ maxWidth: '700px', margin: '2rem auto' }}>
      <h3>{isEditing ? 'Editar' : 'Crear'} Película</h3>
      <form onSubmit={handleSubmit}>
        {apiError && <div className="api-error">{apiError}</div>}
        
        <FormInput
          label="Título"
          type="text"
          name="title"
          value={formData.title}
          onChange={onChange}
          error={formErrors.title}
        />
        
        <div style={{ display: 'flex', gap: '1rem' }}>
          <div style={{ flex: 1 }}>
            <FormInput
              label="Año de Estreno"
              type="number"
              name="releaseYear"
              value={formData.releaseYear}
              onChange={onChange}
              error={formErrors.releaseYear}
            />
          </div>
          <div style={{ flex: 2 }}>
            <FormInput
              label="Director"
              type="text"
              name="director"
              value={formData.director}
              onChange={onChange}
              error={formErrors.director}
            />
          </div>
        </div>
        
        <div className="form-group">
          <label htmlFor="genreId">Género</label>
          <select 
            id="genreId" 
            name="genreId" 
            value={formData.genreId} 
            onChange={onChange}
            className={formErrors.genreId ? 'input-error' : ''}
            style={{ width: '100%', padding: '0.75rem', border: '1px solid #ccc', borderRadius: '4px' }}
          >
            <option value="">-- Selecciona un género --</option>
            {genres.map(g => (
              <option key={g.id} value={g.id}>{g.genreName}</option>
            ))}
          </select>
          {formErrors.genreId && <p className="error-message">{formErrors.genreId}</p>}
        </div>

        <div className="form-group">
          <label htmlFor="synopsis">Sinopsis</label>
          <textarea
            id="synopsis"
            name="synopsis"
            rows="4"
            value={formData.synopsis}
            onChange={onChange}
            style={{ width: '100%', padding: '0.75rem', border: '1px solid #ccc', borderRadius: '4px', boxSizing: 'border-box' }}
          ></textarea>
        </div>
        
        <FormInput
          label="URL del Póster"
          type="text"
          name="posterLink"
          value={formData.posterLink}
          onChange={onChange}
        />
        <FormInput
          label="URL del Tráiler (Ej: YouTube)"
          type="text"
          name="trailerLink"
          value={formData.trailerLink}
          onChange={onChange}
        />
        
        <div style={{ display: 'flex', gap: '1rem', marginTop: '2rem' }}>
          <button type="button" onClick={onCancel} className="btn-secondary" style={{ background: '#6c757d' }}>
            Cancelar
          </button>
          <button type="submit">
            {isEditing ? 'Actualizar Película' : 'Guardar Película'}
          </button>
        </div>
      </form>
    </div>
  );
};

export default MovieForm;