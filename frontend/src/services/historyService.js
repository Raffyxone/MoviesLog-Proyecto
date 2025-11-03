import api from './api';

export const getHistoryByUser = (userId) => {
  return api.get(`/History/${userId}`);
};

export const addMovieToHistory = (userId, movieId, rating) => {
  return api.post('/History', { userld: userId, movield: movieId, rating });
};