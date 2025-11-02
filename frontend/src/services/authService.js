import api from './api';

export const register = (username, email, password) => {
  return api.post('/Auth/register', { username, email, password });
};

export const login = (email, password) => {
  return api.post('/Auth/login', { email, password });
};

export const createAdmin = (username, email, password) => {
  return api.post('/Auth/create-admin', { username, email, password });
};