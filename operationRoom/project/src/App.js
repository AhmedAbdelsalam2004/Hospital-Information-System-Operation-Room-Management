import DoctorRegistrationPage from "./pages/DoctorRegistrationPage";
import PatientRegistrationPage from "./pages/PatientRegistrationPage";
import PatientProfilePage from "./pages/PatientProfilePage";
import { Route, BrowserRouter as Router, Routes } from "react-router-dom";
import "./App.css";
import LogInPage from "./pages/LogInPage";
import HomePage from "./pages/HomePage";

function App() {
  return (
    <Router>
      <Routes>
        {/* <Route path="/" element={<HomePage />} />  */}
        <Route path="/" element={<LogInPage />} />
        <Route path="/doctor-register" element={<DoctorRegistrationPage />} />
        <Route path="/patient-register" element={<PatientRegistrationPage />} /> 
        <Route path="/patient-profile" element={<PatientProfilePage />} />
      </Routes>
    </Router>
  );
}

export default App;
