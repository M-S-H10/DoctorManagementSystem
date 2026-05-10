class ApiConstants {
  // Use http://10.0.2.2:PORT for Android Emulator, or localhost for iOS simulator, or your local machine IP for physical devices.
  static const String baseUrl = 'http://localhost:5293/api'; 
  // Update port based on your launchSettings.json

  static const String login = '$baseUrl/Auth/login';
  static const String register = '$baseUrl/Auth/register';
  static const String doctors = '$baseUrl/Appointment/doctors';
  static const String availableTimes = '$baseUrl/Appointment/available-times';
  static const String book = '$baseUrl/Appointment/book';
}