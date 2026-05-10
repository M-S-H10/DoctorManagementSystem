import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../../models/doctor.dart';
import '../../models/book_appointment_dto.dart';
import '../../viewmodels/booking_viewmodel.dart';
import 'package:intl/intl.dart';

class BookAppointmentView extends StatefulWidget {
  final Doctor doctor;

  const BookAppointmentView({super.key, required this.doctor});

  @override
  State<BookAppointmentView> createState() => _BookAppointmentViewState();
}

class _BookAppointmentViewState extends State<BookAppointmentView> {
  final _formKey = GlobalKey<FormState>();
  
  DateTime? _selectedDate;
  final TextEditingController _nameController = TextEditingController();
  final TextEditingController _phoneController = TextEditingController();
  final TextEditingController _emailController = TextEditingController();

  Future<void> _pickDate(BuildContext context, BookingViewModel viewModel) async {
    final picked = await showDatePicker(
      context: context,
      initialDate: DateTime.now().add(const Duration(days: 1)),
      firstDate: DateTime.now(),
      lastDate: DateTime.now().add(const Duration(days: 30)),
    );
    if (picked != null) {
        setState(() => _selectedDate = picked);
        viewModel.selectedTime = null;
        viewModel.fetchAvailableTimes(widget.doctor.id, picked);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text('Book - ${widget.doctor.name}')),
      body: Consumer<BookingViewModel>(
        builder: (context, viewModel, child) {
          return SingleChildScrollView(
            padding: const EdgeInsets.all(16.0),
            child: Form(
              key: _formKey,
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.stretch,
                children: [
                  ListTile(
                    title: Text(_selectedDate == null 
                      ? 'Select Appointment Date' 
                      : 'Date: ${DateFormat('yyyy-MM-dd').format(_selectedDate!)}'),
                    trailing: const Icon(Icons.calendar_today),
                    shape: RoundedRectangleBorder(
                      borderRadius: BorderRadius.circular(8),
                      side: BorderSide(color: Colors.grey.shade300)
                    ),
                    onTap: () => _pickDate(context, viewModel),
                  ),
                  const SizedBox(height: 16),

                  if (viewModel.isLoading) 
                    const Center(child: Padding(padding: EdgeInsets.all(20), child: CircularProgressIndicator()))
                  else if (viewModel.errorMessage != null)
                    Center(child: Text(viewModel.errorMessage!, style: const TextStyle(color: Colors.red)))
                  else if (_selectedDate != null && viewModel.availableTimes.isEmpty)
                      const Center(child: Text('No slots available for this date.'))
                  else if (_selectedDate != null)
                    Wrap(
                      spacing: 10,
                      children: viewModel.availableTimes.map((time) {
                        final isSelected = viewModel.selectedTime == time;
                        return ChoiceChip(
                          label: Text(time),
                          selected: isSelected,
                          onSelected: (selected) {
                            setState(() => viewModel.selectedTime = selected ? time : null);
                          },
                        );
                      }).toList(),
                    ),

                  const SizedBox(height: 24),
                  const Text('Patient Details', style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
                  const SizedBox(height: 16),
                  TextFormField(
                    controller: _nameController,
                    decoration: const InputDecoration(labelText: 'Patient Name'),
                    validator: (v) => (v == null || v.isEmpty) ? 'Required' : null,
                  ),
                  const SizedBox(height: 16),
                  TextFormField(
                    controller: _phoneController,
                    keyboardType: TextInputType.phone,
                    decoration: const InputDecoration(labelText: 'Phone'),
                    validator: (v) => (v == null || v.isEmpty) ? 'Required' : null,
                  ),
                  const SizedBox(height: 16),
                  TextFormField(
                    controller: _emailController,
                    keyboardType: TextInputType.emailAddress,
                    decoration: const InputDecoration(labelText: 'Email'),
                    validator: (v) => (v == null || !v.contains('@')) ? 'Valid email required' : null,
                  ),
                  const SizedBox(height: 32),

                  ElevatedButton(
                    onPressed: viewModel.isLoading ? null : () async {
                      if (_formKey.currentState!.validate()) {
                        if (_selectedDate == null) {
                            ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Please select a date')));
                            return;
                        }
                        if (viewModel.selectedTime == null) {
                            ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Please select a time slot')));
                            return;
                        }

                        final dto = BookAppointmentDto(
                          doctorId: widget.doctor.id,
                          patientName: _nameController.text,
                          phone: _phoneController.text,
                          email: _emailController.text,
                          date: _selectedDate!.toIso8601String(),
                          time: viewModel.selectedTime!,
                        );

                        final success = await viewModel.bookAppointment(dto);
                        if (success && mounted) {
                          ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Booked successfully!')));
                          Navigator.pop(context);
                        } else if (mounted) {
                           ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(viewModel.errorMessage ?? 'Booking failed')));
                        }
                      }
                    },
                    child: Padding(
                      padding: const EdgeInsets.all(16.0),
                      child: viewModel.isLoading 
                          ? const CircularProgressIndicator(color: Colors.white)
                          : const Text('Confirm Booking', style: TextStyle(fontSize: 18)),
                    ),
                  )
                ],
              ),
            ),
          );
        },
      ),
    );
  }

  @override
  void dispose() {
    _nameController.dispose();
    _phoneController.dispose();
    _emailController.dispose();
    super.dispose();
  }
}