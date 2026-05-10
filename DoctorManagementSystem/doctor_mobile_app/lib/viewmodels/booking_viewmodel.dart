import 'package:flutter/material.dart';
import '../repositories/appointment_repository.dart';
import '../models/book_appointment_dto.dart';

class BookingViewModel extends ChangeNotifier {
  final AppointmentRepository _repository = AppointmentRepository();

  bool isLoading = false;
  List<String> availableTimes = [];
  String? errorMessage;
  String? selectedTime;

  Future<void> fetchAvailableTimes(int doctorId, DateTime date) async {
    if (date.weekday == DateTime.friday || date.weekday == DateTime.saturday) {
      errorMessage = "Not allowed on weekends";
      availableTimes = [];
      notifyListeners();
      return;
    }

    isLoading = true;
    errorMessage = null;
    notifyListeners();

    try {
      availableTimes = await _repository.getAvailableTimes(doctorId, date);
    } catch (e) {
      errorMessage = e.toString();
    } finally {
      isLoading = false;
      notifyListeners();
    }
  }

  Future<bool> bookAppointment(BookAppointmentDto dto) async {
    isLoading = true;
    errorMessage = null;
    notifyListeners();

    try {
      await _repository.bookAppointment(dto);
      isLoading = false;
      notifyListeners();
      return true;
    } catch (e) {
      errorMessage = e.toString();
      isLoading = false;
      notifyListeners();
      return false;
    }
  }
}