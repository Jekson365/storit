import React, { useState } from 'react'
import { Stack } from '@mui/material'
import { NavLink, useNavigate } from 'react-router-dom'
import { useLogin } from '../hooks/auth/useLogin'

export default function Login() {
  const { login } = useLogin();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState(null);
  const navigate = useNavigate();

  const handleSubmit = async () => {
    try {
      await login({ email, password });
      window.location.href = "/"
    } catch (err) {
      setError('ელ-ფოსტა ან პაროლი არასწორია');
    }
  };

  return (
    <div className="in-center">
      <div className="auth-box">
        <Stack direction="column" alignItems="center" gap={3}>
          <div className='header-title'>ავტორიზაცია</div>

          <input 
            type="text" 
            className="custom-input" 
            placeholder="ელ-ფოსტა" 
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />

          <input 
            type="password" 
            className="custom-input" 
            placeholder="პაროლი" 
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />

          <button className="custom-button" onClick={handleSubmit}>
            შესვლა
          </button>

          {error && <div className="alert-text" style={{ color: 'red' }}>{error}</div>}

          <div className="alert-text">
            <NavLink to="/register">რეგისტრაცია</NavLink>
          </div>
        </Stack>
      </div>
    </div>
  )
}
