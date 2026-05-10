import 'package:flutter/material.dart';
import '../../models/doctor.dart';
import '../booking/book_appointment_view.dart';

class DoctorDetailsView extends StatelessWidget {
  final Doctor doctor;

  const DoctorDetailsView({super.key, required this.doctor});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text(doctor.name)),
      body: SingleChildScrollView(
        padding: const EdgeInsets.all(16.0),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            Center(
              child: CircleAvatar(
                radius: 60,
                backgroundImage: doctor.imageUrl.isNotEmpty ? NetworkImage(doctor.imageUrl) : null,
                child: doctor.imageUrl.isEmpty ? const Icon(Icons.person, size: 60) : null,
              ),
            ),
            const SizedBox(height: 24),
            Text(
              doctor.name,
              style:Theme.of(context).textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.bold),
              textAlign: TextAlign.center,
            ),
            const SizedBox(height: 8),
            Text(
              doctor.specialization,
              style: Theme.of(context).textTheme.titleMedium?.copyWith(color: Colors.grey[700]),
              textAlign: TextAlign.center,
            ),
            const SizedBox(height: 16),
            Card(
              child: Padding(
                padding: const EdgeInsets.all(16.0),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    const Text('About', style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
                    const SizedBox(height: 8),
                    Text(
                      doctor.description.isNotEmpty ? doctor.description : 'No description provided.',
                      style: const TextStyle(fontSize: 16, height: 1.5),
                    ),
                  ],
                ),
              ),
            ),
            const SizedBox(height: 32),
            ElevatedButton(
              onPressed: doctor.isAvailable
                  ? () {
                      Navigator.push(
                        context,
                        MaterialPageRoute(builder: (_) => BookAppointmentView(doctor: doctor)),
                      );
                    }
                  : null, // Disabled if unavailable
              child: Padding(
                padding: const EdgeInsets.all(16.0),
                child: Text(
                  doctor.isAvailable ? 'Book Appointment' : 'Currently Unavailable',
                  style: const TextStyle(fontSize: 18),
                ),
              ),
            )
          ],
        ),
      ),
    );
  }
}