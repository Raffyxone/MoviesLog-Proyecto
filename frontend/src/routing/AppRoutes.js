import React from 'react';
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { useAuth } from '../hooks/useAuth';

import Navbar from '../components/layout/Navbar';

import Login from '../pages/auth/Login';
import Register from '../pages/auth/Register';
import Home from '../pages/Home';

import MyWatchlist from '../pages/MyWatchlist';
import MyHistory from '../pages/MyHistory';

import AdminDashboard from '../pages/admin/AdminDashboard';
import ManageMovies from '../pages/admin/ManageMovies';
import ManageGenres from '../pages/admin/ManageGenres';
import ManageAdmins from '../pages/admin/ManageAdmins';

import ProtectedRoute from './ProtectedRoute';

const AppRoutes = () => {
  const { isAuthenticated } = useAuth();

  return (
    <BrowserRouter>
      <Navbar />
      <div className="container">
        <Routes>
          <Route path="/login" element={!isAuthenticated ? <Login /> : <Navigate to="/" />} />
          <Route path="/register" element={!isAuthenticated ? <Register /> : <Navigate to="/" />} />

          <Route path="/" element={<Home />} />

          <Route element={<ProtectedRoute />}>
            <Route path="/my-watchlist" element={<MyWatchlist />} />
            <Route path="/my-history" element={<MyHistory />} />
          </Route>

          <Route element={<ProtectedRoute adminOnly={true} />}>
            <Route path="/admin" element={<AdminDashboard />} />
            <Route path="/admin/movies" element={<ManageMovies />} />
            <Route path="/admin/genres" element={<ManageGenres />} />
            <Route path="/admin/users" element={<ManageAdmins />} />
          </Route>

          <Route path="*" element={<Navigate to="/" />} />
        </Routes>
      </div>
    </BrowserRouter>
  );
};

export default AppRoutes;