import api from './api';

export const getWatchlistByUser = (userId) => {
  return api.get(`/Watchlist/${userId}`);
};

export const addMovieToWatchlist = (userId, movieId) => {
  return api.post('/Watchlist', { userld: userId, movield: movieId });
};

export const removeMovieFromWatchlist = (id) => {
  return api.delete(`/Watchlist/${id}`);
};