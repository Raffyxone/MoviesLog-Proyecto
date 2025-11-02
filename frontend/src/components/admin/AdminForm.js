import React, { useState } from 'react';
import FormInput from '../common/FormInput';

const AdminForm = ({ onSubmit, apiError }) => {
  const [formData, setFormData] = useState({
    username: '',
    email: '',
    password: '',
    confirmPassword: '',
  });
  const [errors, setErrors] = useState({});

  const { username, email, password, confirmPassword } = formData;

  const onChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
    if (errors[e.target.name]) {
      setErrors({ ...errors, [e.target.name]: null });
    }
  };

  const validateForm = () => {
    const newErrors = {};
    if (!username.trim()) newErrors.username = 'El nombre de usuario es obligatorio';
    if (!email.trim()) newErrors.email = 'El email es obligatorio';
    if (!password) newErrors.password = 'La contraseña es obligatoria';
    if (password !== confirmPassword) newErrors.confirmPassword = 'Las contraseñas no coinciden';
    
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    if (!validateForm()) {
      return;
    }
    onSubmit(username, email, password);
  };

  return (
    <div className="form-container" style={{ maxWidth: '600px', margin: '2rem auto' }}>
      <h3>Crear Nuevo Administrador</h3>
      <form onSubmit={handleSubmit}>
        {apiError && <div className="api-error">{apiError}</div>}
        <FormInput
          label="Nombre de Usuario"
          type="text"
          name="username"
          value={username}
          onChange={onChange}
          error={errors.username}
        />
        <FormInput
          label="Email"
          type="email"
          name="email"
          value={email}
          onChange={onChange}
          error={errors.email}
        />
        <FormInput
          label="Contraseña"
          type="password"
          name="password"
          value={password}
          onChange={onChange}
          error={errors.password}
        />
        <FormInput
          label="Confirmar Contraseña"
          type="password"
          name="confirmPassword"
          value={confirmPassword}
          onChange={onChange}
          error={errors.confirmPassword}
        />
        <button type="submit" style={{ marginTop: '1rem' }}>Crear Administrador</button>
      </form>
    </div>
  );
};

export default AdminForm;