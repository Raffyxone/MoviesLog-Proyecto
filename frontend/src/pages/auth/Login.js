import React, { useState } from 'react';
import { useAuth } from '../../hooks/useAuth';
import { useNavigate } from 'react-router-dom';
import FormInput from '../../components/common/FormInput';

const Login = () => {
  const [formData, setFormData] = useState({ email: '', password: '' });
  const [errors, setErrors] = useState({});
  const [apiError, setApiError] = useState('');
  
  const { login } = useAuth();
  const navigate = useNavigate();

  const { email, password } = formData;

  const onChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
    if (errors[e.target.name]) {
      setErrors({ ...errors, [e.target.name]: null });
    }
  };

  const validateForm = () => {
    const newErrors = {};
    if (!email.trim()) newErrors.email = 'El email es obligatorio';
    if (!password) newErrors.password = 'La contraseña es obligatoria';
    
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
      await login(email, password);
      
      navigate('/');

    } catch (error) {
      if (error.response && error.response.data) {
        setApiError(error.response.data.message || 'Error en el inicio de sesión');
      } else {
        setApiError('Error de red. Inténtalo de nuevo.');
      }
    }
  };

  return (
    <div className="form-container">
      <h2>Iniciar Sesión</h2>
      <form onSubmit={onSubmit}>
        {apiError && <div className="api-error">{apiError}</div>}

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
        <button type="submit">Entrar</button>
      </form>
    </div>
  );
};

export default Login;