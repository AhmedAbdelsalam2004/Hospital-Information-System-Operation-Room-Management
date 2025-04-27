import DoctorRegistrationPage from 'pages/DoctorRegistrationPage';
import { Route, BrowserRouter as Router, Routes } from 'react-router-dom';
import './App.css';
import LogInPage from './pages/LogInPage';

function App() {
  return (
    <Router>
      <Routes>
        <Route path="/" element={<LogInPage />} />
        <Route path="/doctor-register" element={<DoctorRegistrationPage/>} />
        <Route path="/patient-register" element={<div>Patient Registration Page (Not created yet)</div>} />
      </Routes>
    </Router>
  );
}

export default App;
