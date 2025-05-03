

| Name | ID |
| --- | --- |
| Ahmed Ahmed Mokhtar  | 9230119 |
| Ahmed Mohamed Abdelsalam | 9230175 |
| Osama Magdy Ali | 9230206 |
| Amira Yasser Mohamed  | 9230248 |
| Menna Allah khalifa  | 9231071 |

## Phase 1 Overview

In this phase, we focused on:

- Designing the **database schema** for the selected department.
- Implementing the **login**, **registration**, and **profile** pages for patients.
  
video: [Database-Team7-Phase 1-video](https://drive.google.com/drive/folders/1Dor6Wa-wTO7PF5oWMS4aLC8ekvAEdTmE?usp=sharing)

## set up 

Step 1: install Node.js from [official website](https://nodejs.org/en/download/)


Step 2: Navigate to your frontend directory and install the required Node modules:

  ```bash
   cd operationRoom/project  # the front dir
   npm install 
  ```

Step 3: Add Useful Packages
  ```bash
   npm install axios --save
   npm install react-router-dom
   npm install react-icons
  ```

Step 4: Run the frontend
  ```bash
   npm run start
  ```

Step 5: Navigate to the root backend directory and run the .NET server:
  ```bash
 cd ./operationRoom/
 dotnet run 
  ```


## Features Implemented

### Database Design

- A normalized relational schema for managing patient records and user authentication.
- Includes entities like:
    - `Patient`
    - `Users`
    - `Operation`
- ER Diagram and SQL schema files

### Pages

We used React.js in front to make:

- **Home Page** – get an overview about the website.

![homepage.jpeg](homepage.jpeg)


- **Login Page** – Allows registered patients and doctors to securely log in.

![login.png](login.png)

- **Doctor Register Page** – Enables new Doctors to sign up with validation and hashing

![DoctorRegister.jpeg](DoctorRegister.jpeg)

- **Patient Register Page** – Enables new Patient to sign up with validation and hashing

![PatientRegister.jpeg](PatientRegister.jpeg)

- **Profile Page** – Displays patient details fetched from the database

![PatientProfile.png](PatientProfile.png)

### Relational Model

![Database.png](Database.png)


