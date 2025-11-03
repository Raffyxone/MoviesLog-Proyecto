import React from 'react';

const FormInput = ({ label, type, name, value, onChange, error }) => {
  return (
    <div className="form-group">
      <label htmlFor={name}>{label}</label>
      <input
        type={type}
        id={name}
        name={name}
        value={value}
        onChange={onChange}
        className={error ? 'input-error' : ''}
      />
      {/* Aquí se muestra el error de validación */}
      {error && <p className="error-message">{error}</p>}
    </div>
  );
};

export default FormInput;