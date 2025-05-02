import React, { useState, useEffect, useCallback } from "react";
import "./PatientProfile.css";
import NavBar from "./NavBar.jsx";
import axios from "axios";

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
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [successMessage, setSuccessMessage] = useState("");


  // Get user ID from localStorage after login
  const userId = localStorage.getItem("userId") || 1; // Default for testing

  const fetchPatientData = useCallback(async () => {
    try {
      setLoading(true);
      const response = await axios.get(`http://localhost:5267/patient-profile?userId=${userId}`);

      // Map API response to component state
      setPatientData({
        name: response.data.name || `${response.data.firstName} ${response.data.lastName}`,
        nationalID: response.data.ssn || "",
        gender: response.data.gender || "",
        bloodGroup: response.data.bloodGroup || "",
        dateOfBirth: response.data.birthdate || "",
        insurance: response.data.insurance || "",
        phoneNumber: response.data.phoneNumber || "",
        emailAddress: response.data.email || "",
        address: response.data.address || "",
      });
      setLoading(false);
    } catch (error) {
      console.error("Error fetching profile data:", error);
      setError("Failed to load profile data. Please try again later.");
      setLoading(false);
    }
  }, [userId]);

  // Fetch patient data when component mounts
  useEffect(() => {
    fetchPatientData();
  }, [fetchPatientData]);

  function HandleEdit() {
    if (isEditing) {
      // Save changes to backend
      saveProfileChanges();
    } else {
      // Enter edit mode
      setIsEditing(true);
    }
  }

  const saveProfileChanges = async () => {
    try {
      const response = await axios.put("http://localhost:5267/patient-profile", {
        Id: userId,
        Gender: patientData.gender,
        BloodGroup: patientData.bloodGroup,
        Insurance: patientData.insurance,
        PhoneNumber: patientData.phoneNumber,
        EmailAddress: patientData.emailAddress,
        Address: patientData.address,
      });

      if (response.data.message) {
        setSuccessMessage("Profile updated successfully!");
        setTimeout(() => setSuccessMessage(""), 3000);
      }

      setIsEditing(false);
    } catch (error) {
      console.error("Error updating profile:", error);
      setError("Failed to update profile. Please try again.");
      setTimeout(() => setError(""), 3000);
    }
  };

  return (
      <div className="profile-container">
        <NavBar />

        <main className="profile-main">
          {loading ? (
              <div className="loading">Loading profile data...</div>
          ) : (
              <>
                {error && <div className="error-message">{error}</div>}
                {successMessage && <div className="success-message">{successMessage}</div>}

                <section className="profile-info">
                  <div className="profile-image">
                    <div className="image-placeholder" />
                    <a href="#" onClick={(e) => e.preventDefault()}>Change Photo</a>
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
                          <input
                              type="text"
                              value={patientData.insurance}
                              onChange={(e) =>
                                  setPatientData({
                                    ...patientData,
                                    insurance: e.target.value,
                                  })
                              }
                          />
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
                    {isEditing ? (
                        <input
                            type="email"
                            value={patientData.emailAddress}
                            onChange={(e) =>
                                setPatientData({
                                  ...patientData,
                                  emailAddress: e.target.value,
                                })
                            }
                        />
                    ) : (
                        <input disabled value={patientData.emailAddress} />
                    )}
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
              </>
          )}
        </main>
      </div>
  );
}

export default PatientProfile;
