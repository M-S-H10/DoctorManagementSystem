import 'package:flutter/material.dart';
import '../models/doctor.dart';
import '../repositories/appointment_repository.dart';

class HomeViewModel extends ChangeNotifier {
  final AppointmentRepository _repository = AppointmentRepository();

  List<Doctor> doctors = [];
  bool isLoading = false;
  String? errorMessage;
  int currentPage = 1;
  bool hasMore = true;
  String currentSpecialization = 'All';

  Future<void> fetchDoctors({bool reset = false}) async {
    if (reset) {
      currentPage = 1;
      doctors = [];
      hasMore = true;
    }

    if (!hasMore) return;

    isLoading = true;
    errorMessage = null;
    notifyListeners();

    try {
      final newDoctors = await _repository.getDoctors(
        currentPage,
        specialization: currentSpecialization,
      );

      if (newDoctors.isEmpty || newDoctors.length < 3) {
        hasMore = false;
      }

      doctors.addAll(newDoctors);
      currentPage++;
    } catch (e) {
      errorMessage = e.toString();
    } finally {
      isLoading = false;
      notifyListeners();
    }
  }

  Future<void> setSpecialization(String specialization) async {
    currentSpecialization = specialization;
    await fetchDoctors(reset: true);
  }
}