import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { register } from '../../services/authService';
import FormInput from '../../components/common/FormInput';

const Register = () => {
  const [formData, setFormData] = useState({
    username: '',
    email: '',
    password: '',
    confirmPassword: '',
  });
  
  const [errors, setErrors] = useState({});
  const [apiError, setApiError] = useState('');
  
  const navigate = useNavigate();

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
    else if (!/\S+@\S+\.\S+/.test(email)) newErrors.email = 'El email no es válido';
    if (!password) newErrors.password = 'La contraseña es obligatoria';
    else if (password.length < 6) newErrors.password = 'La contraseña debe tener al menos 6 caracteres';
    if (password !== confirmPassword) newErrors.confirmPassword = 'Las contraseñas no coinciden';
    
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const onSubmit = async (e) => {
    e.preventDefault();
    setApiError('');

    if (!validateForm()) {
      return;
    }

    try {
      const response = await register(username, email, password);
      
      console.log('Registro exitoso:', response.data.message);
      
      navigate('/login');

    } catch (error) {
      if (error.response && error.response.data) {
        setApiError(error.response.data.message || 'Error en el registro');
      } else {
        setApiError('Error de red. Inténtalo de nuevo.');
      }
    }
  };

  return (
    <div className="form-container">
      <h2>Crear Cuenta</h2>
      <form onSubmit={onSubmit}>
        {/* Mostramos el error de la API aquí */}
        {apiError && <div className="api-error">{apiError}</div>}

        <FormInput
          label="Nombre de Usuario"
          type="text"
          name="username"
          value={username}
          onChange={onChange}
          error={errors.username} // Pasamos el error al componente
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
        <button type="submit">Registrarse</button>
      </form>
    </div>
  );
};

export default Register;