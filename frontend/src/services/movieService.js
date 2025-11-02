import api from './api';

export const getAllMovies = (title, genreId) => {
  return api.get('/Movies', { params: { title, genreId } });
};

export const getMovieById = (id) => {
  return api.get(`/Movies/${id}`);
};

export const createMovie = (movieDto) => {
  return api.post('/Movies', movieDto);
};

export const updateMovie = (movieDto) => {
  return api.put('/Movies', movieDto);
};

export const deleteMovie = (id) => {
  return api.delete(`/Movies/${id}`);
};