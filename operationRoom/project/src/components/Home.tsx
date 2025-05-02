import React from "react";
import Navbar from "./NavBar.jsx";
import "./Home.css";
import HomePageBed from "../assets/HomePageBed.png";

function Home() {
  return (
    <div className="home-container">
        <Navbar page="home"/>
      <div className="home-content">
        <h1>Our Services</h1>
        <p>we provide a comprehensive suite of solutions designed to optimize the efficiency, safety, and effectiveness of every procedure</p>
        <div className="row-cards">
          <div className="col-md-4 col-sm-12">
            <div className="card">
              <img src={HomePageBed} className="row-image" />
              <p>Operation Room Workflow Management</p>
            </div>
          </div>
          <div className="col-md-4 col-sm-12">
            <div className="card">
              <h2>Card 2</h2>
              <p>Content for Card 2</p>
            </div>
          </div>
          <div className="col-md-4 col-sm-12">
            <div className="card">
              <h2>Card 3</h2>
              <p>Content for Card 3</p>
            </div>
          </div>

        </div>
      </div>
    </div>
  );
}

export default Home;