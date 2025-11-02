import api from './api';

export const getAllGenres = () => {
  return api.get('/Genres');
};

export const createGenre = (genreName) => {
  return api.post('/Genres', { genreName });
};

export const deleteGenre = (id) => {
  return api.delete(`/Genres/${id}`);
};