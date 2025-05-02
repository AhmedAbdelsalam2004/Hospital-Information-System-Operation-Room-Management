import React from "react";
import Navbar from "./NavBar.jsx";

function Home() {
  return (
    <div className="home-container">
        <Navbar page="home"/>
      <h1>Welcome to the Home Page</h1>
      <p>This is the home page of the application.</p>
    </div>
  );
}

export default Home;