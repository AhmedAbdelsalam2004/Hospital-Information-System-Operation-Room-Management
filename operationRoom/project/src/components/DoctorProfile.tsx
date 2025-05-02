import React, { useState, useEffect, useCallback } from "react";
import "./DoctorProfile.css";
import NavBar from "./NavBar.jsx";
import axios from "axios";

function DoctorProfile() {
  const [patientData, setPatientData] = useState({
    name: "",
    nationalID: "",
    gender: "",
    department: "",
    dateOfBirth: "",
    phoneNumber: "",
    emailAddress: "",
    address: "",
    profileImage: null,
  });

  const [isEditing, setIsEditing] = useState(false);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [successMessage, setSuccessMessage] = useState("");

  const userId = localStorage.getItem("userId") || 1;

  const fetchPatientData = useCallback(async () => {
    try {
      setLoading(true);
      const response = await axios.get(
        `http://localhost:5267/patient-profile?userId=${userId}`
      );

      setPatientData({
        name:
          response.data.name ||
          `${response.data.firstName} ${response.data.lastName}`,
        nationalID: response.data.ssn || "",
        gender: response.data.gender || "",
        department: response.data.department || "",
        dateOfBirth: response.data.birthdate || "",
        phoneNumber: response.data.phoneNumber || "",
        emailAddress: response.data.email || "",
        address: response.data.address || "",
        profileImage: response.data.profileImage || null,
      });

      setLoading(false);
    } catch (error) {
      console.error("Error fetching profile data:", error);
      setError("Failed to load profile data. Please try again later.");
      setLoading(false);
    }
  }, [userId]);

  useEffect(() => {
    fetchPatientData();
  }, [fetchPatientData]);

  function HandleEdit() {
    if (isEditing) {
      saveProfileChanges();
    } else {
      setIsEditing(true);
    }
  }
  const saveProfileChanges = async () => {
    try {
      let base64Image = patientData.profileImage;

      if (patientData.profileImage instanceof File) {
        // Validate file type
        if (
          !["image/jpeg", "image/png"].includes(patientData.profileImage.type)
        ) {
          setError("Only JPEG/PNG images allowed");
          return;
        }

        // Validate file size
        if (patientData.profileImage.size > 2 * 1024 * 1024) {
          setError("Image must be smaller than 2MB");
          return;
        }

        base64Image = await new Promise((resolve, reject) => {
          const reader = new FileReader();
          reader.onloadend = () => resolve(reader.result as string);
          reader.onerror = reject;
          reader.readAsDataURL(patientData.profileImage as File);
        });
      }

      const response = await axios.put(
        "http://localhost:5267/patient-profile",
        {
          Id: userId,
          Name: patientData.name,
          Gender: patientData.gender,
          department: patientData.department,
          PhoneNumber: patientData.phoneNumber,
          EmailAddress: patientData.emailAddress,
          Address: patientData.address,
          ProfileImage: base64Image, // Send Base64 string
        }
      );

      if (response.data.message) {
        setSuccessMessage("Profile updated successfully!");
        setTimeout(() => setSuccessMessage(""), 3000);
      }

      setIsEditing(false);
    } catch (error) {
      console.error("Update error:", error);
      setError("Update failed - check network connection");
    }
  };

  return (
    <div className="profile-container">
      <NavBar page="doctor" />

      <main className="profile-main">
        {loading ? (
          <div className="loading">Loading profile data...</div>
        ) : (
          <>
            {error && <div className="error-message">{error}</div>}
            {successMessage && (
              <div className="success-message">{successMessage}</div>
            )}

            <section className="profile-info">
              <div className="profile-image">
                {patientData.profileImage ? (
                  <img
                    src={
                      patientData.profileImage instanceof File
                        ? URL.createObjectURL(patientData.profileImage)
                        : patientData.profileImage
                    }
                    alt="Profile"
                    className="image-placeholder"
                  />
                ) : (
                  <div className="image-placeholder"></div>
                )}

                <input
                  type="file"
                  accept="image/*"
                  id="profilePicInput"
                  style={{ display: "none" }}
                  // In the file input onChange handler
                  onChange={(e) => {
                    const file = e.target.files[0];
                    if (file) {
                      // Validate file type and size
                      if (!file.type.startsWith("image/")) {
                        setError("Only image files are allowed");
                        return;
                      }
                      if (file.size > 2 * 1024 * 1024) {
                        setError("Image must be smaller than 2MB");
                        return;
                      }

                      const reader = new FileReader();
                      reader.onloadend = () => {
                        setPatientData((prev) => ({
                          ...prev,
                          profileImage: file, // Store File for preview
                        }));
                      };
                      reader.readAsDataURL(file);
                    }
                  }}
                />

                {isEditing && (
                  <a
                    href="#"
                    onClick={(e) => {
                      e.preventDefault();
                      document.getElementById("profilePicInput").click();
                    }}
                  >
                    Change Photo
                  </a>
                )}
              </div>

              <div className="profile-details">
                <div className="row">
                  <label>Name:</label>
                  {isEditing ? (
                    <input
                      type="text"
                      value={patientData.name}
                      onChange={(e) =>
                        setPatientData({
                          ...patientData,
                          name: e.target.value,
                        })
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
                        setPatientData({
                          ...patientData,
                          gender: e.target.value,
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
                      <option value="">Select gender</option>
                      <option value="Male">Male</option>
                      <option value="Female">Female</option>
                    </select>
                  ) : (
                    <input disabled value={patientData.gender} />
                  )}

                  <label>Department:</label>
                  {isEditing ? (
                    <select
                      value={patientData.department}
                      onChange={(e) =>
                        setPatientData({
                          ...patientData,
                          department: e.target.value,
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
                      <option value="">Select Department</option>
                      <option value="Cardiology">Cardiology</option>
                      <option value="Dermatology">Dermatology</option>
                      <option value="Endocrinology">Endocrinology</option>
                      <option value="Gastroenterology">Gastroenterology</option>
                      <option value="Neurology">Neurology</option>
                      <option value="Obstetrics">Obstetrics</option>
                      <option value="Oncology">Oncology</option>
                      <option value="Ophthalmology">Ophthalmology</option>
                      <option value="Orthopedics">Orthopedics</option>
                      <option value="Pediatrics">Pediatrics</option>
                      <option value="Psychiatry">Psychiatry</option>
                      <option value="Radiology">Radiology</option>
                      <option value="Urology">Urology</option>
                    </select>
                  ) : (
                    <input disabled value={patientData.department} />
                  )}
                </div>

                <div className="row">
                  <label>Date of Birth:</label>
                  <input disabled value={patientData.dateOfBirth} />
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
              </div>

              <div className="row">
                <label>Address:</label>
                {isEditing ? (
                  <input
                    type="text"
                    value={patientData.address}
                    onChange={(e) =>
                      setPatientData({
                        ...patientData,
                        address: e.target.value,
                      })
                    }
                  />
                ) : (
                  <input disabled value={patientData.address} />
                )}
                <button className="edit-button" onClick={HandleEdit}>
                  {isEditing ? "Save Changes" : "Edit profile"}
                </button>
              </div>
            </section>
          </>
        )}
      </main>
    </div>
  );
}

export default DoctorProfile;
