import React, { useState } from 'react';
import AdminForm from '../../components/admin/AdminForm';
import { createAdmin } from '../../services/authService';

const ManageAdmins = () => {
  const [apiError, setApiError] = useState('');
  const [successMessage, setSuccessMessage] = useState('');

  const handleSubmit = async (username, email, password) => {
    setApiError('');
    setSuccessMessage('');
    try {
      const response = await createAdmin(username, email, password);
      setSuccessMessage(`¡Administrador "${response.data.data.username}" creado con éxito!`);
    } catch (err) {
      const msg = err.response?.data?.message || 'Error al crear el administrador.';
      setApiError(msg);
    }
  };

  return (
    <div>
      <h2>Gestionar Administradores</h2>
      {successMessage && <div className="api-success" style={{ 
          backgroundColor: '#d4edda', 
          color: '#155724', 
          padding: '1rem', 
          borderRadius: '4px', 
          maxWidth: '600px', 
          margin: '1rem auto',
          textAlign: 'center'
        }}>
        {successMessage}
      </div>}
      <AdminForm onSubmit={handleSubmit} apiError={apiError} />
    </div>
  );
};

export default ManageAdmins;