import './App.css';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import LogInPage from './pages/LogInPage';

function App() {
  return (
    <Router>
      <Routes>
        <Route path="/" element={<LogInPage />} />
        <Route path="/doctor-register" element={<div>Doctor Registration Page (Not created yet)</div>} />
        <Route path="/patient-register" element={<div>Patient Registration Page (Not created yet)</div>} />
      </Routes>
    </Router>
  );
}

export default App;
