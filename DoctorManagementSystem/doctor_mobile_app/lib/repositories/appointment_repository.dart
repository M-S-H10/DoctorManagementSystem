import 'dart:convert';
import 'package:http/http.dart' as http;
import '../core/constants/api_constants.dart';
import '../models/doctor.dart';
import '../models/book_appointment_dto.dart';
import '../core/storage/secure_storage.dart';

class AppointmentRepository {
  Future<Map<String, String>> getAuthHeaders() async {
    final token = await SecureStorage.getToken();
    final headers = {'Content-Type': 'application/json'};
    if (token != null) {
      headers['Authorization'] = 'Bearer $token';
    }
    return headers;
  }

  Future<List<Doctor>> getDoctors(int page, {String specialization = 'All'}) async {
    final uri = Uri.parse('${ApiConstants.doctors}?specialization=$specialization&page=$page');
    final response = await http.get(uri, headers: await getAuthHeaders());

    if (response.statusCode == 200) {
      final data = jsonDecode(response.body);
      return (data['data'] as List).map((json) => Doctor.fromJson(json)).toList();
    } else {
      throw Exception('Failed to load doctors');
    }
  }

  Future<List<String>> getAvailableTimes(int doctorId, DateTime date) async {
    final dateStr = date.toIso8601String().split('T')[0];
    final uri = Uri.parse('${ApiConstants.availableTimes}?doctorId=$doctorId&date=$dateStr');
    final response = await http.get(uri, headers: await getAuthHeaders());

    if (response.statusCode == 200) {
      return List<String>.from(jsonDecode(response.body));
    } else {
      throw Exception('Failed to fetch available times: ${response.statusCode}');
    }
  }

  Future<void> bookAppointment(BookAppointmentDto dto) async {
    final response = await http.post(
      Uri.parse(ApiConstants.book),
      headers: await getAuthHeaders(),
      body: jsonEncode(dto.toJson()),
    );

    if (response.statusCode != 200) {
      throw Exception(response.body);
    }
  }
}