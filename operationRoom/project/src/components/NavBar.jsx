// Navbar.jsx
import React from 'react';
import './NavBar.css';

function Navbar(){
    return (
        <nav className="navbar">
        <div className="logo">
            <span>THE</span>
            <br />
            <span>LANNISTERS</span>
        </div>
        <div className="nav-links">
            <a href="#" className="active">Profile</a>
            <a href="#">Appointments</a>
            <a href="#">Doctors</a>
            <a href="#" className="logout">LogOut</a>
        </div>
        </nav>
    );
}

export default Navbar;
