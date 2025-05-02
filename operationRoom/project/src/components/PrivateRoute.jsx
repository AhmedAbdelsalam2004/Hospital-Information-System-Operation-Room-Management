// utils/PrivateRoute.jsx
import { Outlet, Navigate } from 'react-router-dom';

const PrivateRoute = () => {
    const userId = localStorage.getItem('userId'); // or use your auth logic
    return userId ? <Outlet /> : <Navigate to="/patient-profile" />;
};

export default PrivateRoute;
