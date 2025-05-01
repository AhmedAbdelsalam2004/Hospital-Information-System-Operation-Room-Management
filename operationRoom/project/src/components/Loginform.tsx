import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import './Loginform.css';
import doctorIcon from '../assets/doctor-icon.png';
import patientIcon from '../assets/patient-icon.png';

const LoginForm = () => {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [selectedUserType, setSelectedUserType] = useState(null);
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();

    try {
      const response = await fetch('http://localhost:5267/login', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json', // Change to JSON
        },
        body: JSON.stringify({  // Send data as JSON
          email: email,
          password: password
        })
      });

      if (response.redirected) {
        // Handle redirect to /main
        window.location.href = response.url;
      } else {
        const result = await response.json();
        console.log('Login result:', result);
      }
    } catch (error) {
      console.error('Login error:', error);
    }
  };


  const selectDoctor = () => {
    setSelectedUserType('doctor');
  
    setTimeout(() => {
      navigate('/doctor-register');
    }, 300);
  };

  const selectPatient = () => {
    setSelectedUserType('patient');
  
    setTimeout(() => {
      navigate('/patient-register');
    }, 300);
  };

  return (
    <div className="login-form">
      <form onSubmit={handleSubmit}>
        <div className="form-group">
          <label htmlFor="email">Email</label>
          <input
            type="email"
            id="email"
            placeholder="Value"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
          />
        </div>
        
        <div className="form-group">
          <label htmlFor="password">Password</label>
          <input
            type="password"
            id="password"
            placeholder="Value"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            required
          />
        </div>
        
        <button type="submit" className="sign-in-btn">Sign In</button>
       
        <div className="forgot-password">
          <a href="#">Forgot password?</a>
        </div>
        
        <div className="register-section">
          <p>You Don't have account? Register As</p>
          <div className="user-types">
            <div 
              className={`user-type ${selectedUserType === 'doctor' ? 'selected' : ''}`} 
              onClick={selectDoctor}
            >
              <img src={doctorIcon} alt="Doctor" className="user-icon" />
              <span>Doctor</span>
            </div>
            <div 
              className={`user-type ${selectedUserType === 'patient' ? 'selected' : ''}`} 
              onClick={selectPatient}
            >
              <img src={patientIcon} alt="Patient" className="user-icon" />
              <span>Patient</span>
            </div>
          </div>
        </div>
      </form>
    </div>
  );
};

export default LoginForm;