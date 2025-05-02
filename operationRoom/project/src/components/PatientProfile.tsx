import React, { useState } from "react";
import "./PatientProfile.css";
import NavBar from "./NavBar.jsx";

function PatientProfile() {
  const [patientData, setPatientData] = useState({
    name: "",
    nationalID: "",
    gender: "",
    bloodGroup: "",
    dateOfBirth: "",
    insurance: "",
    phoneNumber: "",
    emailAddress: "",
    address: "",
  });

  const [isEditing, setIsEditing] = useState(false);

  function HandleEdit() {
    setIsEditing(!isEditing);
  }

  return (
    <div className="profile-container">
      <NavBar page="patient" />

      <main className="profile-main">
        <section className="profile-info">
          <div className="profile-image">
            <div className="image-placeholder" />
            <a href="#">Change Photo</a>
          </div>

          <div className="profile-details">
            <div className="row">
              <label>Name:</label>
              {isEditing ? (
                <input
                  type="text"
                  value={patientData.name}
                  onChange={(e) =>
                    setPatientData({ ...patientData, name: e.target.value })
                  }
                />
              ) : (
                <input disabled value={patientData.name} />
              )}
              <label>National ID:</label>
              <input disabled value={patientData.nationalID} />
            </div>
            <div className="row">
              <label>Gender:</label>
              {isEditing ? (
                <select
                  value={patientData.gender}
                  onChange={(e) =>
                    setPatientData({ ...patientData, gender: e.target.value })
                  }
                  style={{
                    width: "237px",
                    padding: "8px",
                    border: "1px solid #e0e0e0",
                    borderRadius: "4px",
                    backgroundColor: "white",
                    marginRight: "50px",
                  }}
                >
                  <option value="">Select gender</option>
                  <option value="Male">Male</option>
                  <option value="Female">Female</option>
                </select>
              ) : (
                <input disabled value={patientData.gender} />
              )}

              <label>Blood Group:</label>
              {isEditing ? (
                <select
                  value={patientData.bloodGroup}
                  onChange={(e) =>
                    setPatientData({
                      ...patientData,
                      bloodGroup: e.target.value,
                    })
                  }
                  style={{
                    width: "237px",
                    padding: "8px",
                    border: "1px solid #e0e0e0",
                    borderRadius: "4px",
                    backgroundColor: "white",
                    marginRight: "50px",
                  }}
                >
                  <option value="">Select blood group</option>
                  <option value="A+">A+</option>
                  <option value="A-">A-</option>
                  <option value="B+">B+</option>
                  <option value="B-">B-</option>
                  <option value="O+">O+</option>
                  <option value="O-">O-</option>
                  <option value="AB+">AB+</option>
                  <option value="AB-">AB-</option>
                </select>
              ) : (
                <input disabled value={patientData.bloodGroup} />
              )}
            </div>
            <div className="row">
              <label>Date of Birth:</label>
              {isEditing ? (
                <input
                  type="date"
                  value={patientData.dateOfBirth}
                  onChange={(e) =>
                    setPatientData({
                      ...patientData,
                      dateOfBirth: e.target.value,
                    })
                  }
                />
              ) : (
                <input disabled value={patientData.dateOfBirth} />
              )}
              <label>Insurance:</label>
              {isEditing ? (
                <select
                  value={patientData.insurance}
                  onChange={(e) =>
                    setPatientData({
                      ...patientData,
                      insurance: e.target.value,
                    })
                  }
                  style={{
                    width: "237px",
                    padding: "8px",
                    border: "1px solid #e0e0e0",
                    borderRadius: "4px",
                    backgroundColor: "white",
                    marginRight: "50px",
                  }}
                >
                  <option value="">Select Insurance type</option>
                  <option value="Private">Private</option>
                  <option value="Medicare">Medicare</option>
                  <option value="Medicaid">Medicaid</option>
                  <option value="None">None</option>
                  <option value="Other">Other</option>
                </select>
              ) : (
                <input disabled value={patientData.insurance} />
              )}
            </div>
          </div>
        </section>

        <hr />

        <section className="contact-details">
          <h3>Contact Details:</h3>
          <div className="row">
            <label>Phone Number:</label>
            {isEditing ? (
              <input
                type="text"
                value={patientData.phoneNumber}
                onChange={(e) =>
                  setPatientData({
                    ...patientData,
                    phoneNumber: e.target.value,
                  })
                }
              />
            ) : (
              <input disabled value={patientData.phoneNumber} />
            )}
          </div>
          <div className="row">
            <label>Email address:</label>
            <input disabled value={patientData.emailAddress} />
            <button className="edit-button" onClick={HandleEdit}>
              {isEditing ? "Save Changes" : "Edit profile"}
            </button>
          </div>
          <div className="row">
            <label>Address:</label>
            {isEditing ? (
              <input
                type="text"
                value={patientData.address}
                onChange={(e) =>
                  setPatientData({ ...patientData, address: e.target.value })
                }
              />
            ) : (
              <input disabled value={patientData.address} />
            )}
          </div>
        </section>
      </main>
    </div>
  );
}

export default PatientProfile;
