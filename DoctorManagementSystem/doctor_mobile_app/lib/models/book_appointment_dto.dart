class BookAppointmentDto {
  final int doctorId;
  final String patientName;
  final String phone;
  final String email;
  final String date;
  final String time;

  BookAppointmentDto({
    required this.doctorId,
    required this.patientName,
    required this.phone,
    required this.email,
    required this.date,
    required this.time,
  });

  Map<String, dynamic> toJson() {
    return {
      'doctorId': doctorId,
      'patientName': patientName,
      'phone': phone,
      'email': email,
      'date': date,
      'time': time,
    };
  }
}