# Doctor Management System 🩺

Welcome to the Doctor Management System! This project consists of a **.NET Core Backend** and a **Flutter Mobile App**. 

To make it incredibly easy to test, the backend is configured to use an **In-Memory Database**, meaning you don't need to install or configure any SQL databases. Every time you start the server, it automatically fills the database with sample Arabic data (Doctors, Patients, and Appointments) so you can start testing immediately!

---

## 🛠️ Prerequisites
Before running the app, make sure you have the following installed on your computer:
1. [**Flutter SDK**](https://docs.flutter.dev/get-started/install) (For running the mobile app).
2. [**.NET 10.0 SDK**](https://dotnet.microsoft.com/download/dotnet/10.0) (For running the backend server).
3. **Google Chrome** (For the easiest way to run the Flutter app without needing an Android Emulator).

---

## 🚀 How to Run the App

You will need to open **two** separate terminal windows. One for the Backend, and one for the Frontend.

### Step 1: Start the Backend (.NET)
This is the server that handles user authentication and database management.

1. Open a terminal.
2. Navigate to the root directory of the project (where the `.sln` or `.csproj` file is located).
3. Run the following command:
   ```bash
   dotnet run
   ```
4. Wait until you see **"Application started."** in the terminal. The backend is now running on `http://localhost:5293`. Leave this terminal open.

### Step 2: Start the Frontend App (Flutter)
This is the user interface. We will run it in Google Chrome for the easiest setup.

1. Open a **new** terminal.
2. Navigate to the `doctor_mobile_app` folder:
   ```bash
   cd doctor_mobile_app
   ```
3. Install the required Flutter dependencies by running:
   ```bash
   flutter pub get
   ```
4. Start the application in Google Chrome:
   ```bash
   flutter run -d chrome
   ```
5. A Chrome browser window will automatically pop up with the application!

---

## 🧪 Testing the App
Once the app is open in your browser:
- You can create a new account by clicking **Register**.
- Once logged in, you will instantly see a list of pre-configured doctors (د. أحمد خليل, د. سارة منصور, etc.).
- Because the backend seeds data automatically, you can book appointments and browse right away!

---

## ⚠️ Troubleshooting
- **Error: `flutter is not recognized`**: You need to add Flutter to your System `PATH` variables. Make sure you follow the [official Flutter installation guide](https://docs.flutter.dev/get-started/install).
- **Network Error / Failed to Fetch**: Make sure the backend (`dotnet run`) is still running in your other terminal window. The Flutter app needs it to be running to fetch data!
