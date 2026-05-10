import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../../viewmodels/home_viewmodel.dart';
import '../doctor/doctor_details_view.dart';
import '../../core/storage/secure_storage.dart';
import '../auth/login_view.dart';

class HomeView extends StatefulWidget {
  const HomeView({super.key});

  @override
  State<HomeView> createState() => _HomeViewState();
}

class _HomeViewState extends State<HomeView> {
  final ScrollController _scrollController = ScrollController();
  final List<String> specializations = ['All', 'Dentist', 'Cardiologist', 'Neurologist', 'General'];

  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addPostFrameCallback((_) {
      Provider.of<HomeViewModel>(context, listen: false).fetchDoctors(reset: true);
    });

    _scrollController.addListener(() {
      if (_scrollController.position.pixels >= _scrollController.position.maxScrollExtent - 200) {
        final viewModel = Provider.of<HomeViewModel>(context, listen: false);
        if (!viewModel.isLoading && viewModel.hasMore) {
          viewModel.fetchDoctors();
        }
      }
    });
  }

  void _logout() async {
    await SecureStorage.deleteToken();
    if (mounted) {
      Navigator.pushReplacement(context, MaterialPageRoute(builder: (_) => const LoginView()));
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Doctors'),
        actions: [
          IconButton(
            icon: const Icon(Icons.logout),
            onPressed: _logout,
          )
        ],
      ),
      body: Consumer<HomeViewModel>(
        builder: (context, viewModel, child) {
          return Column(
            children: [
              // Filter Row
              SizedBox(
                height: 60,
                child: ListView.builder(
                  scrollDirection: Axis.horizontal,
                  itemCount: specializations.length,
                  itemBuilder: (context, index) {
                    final spec = specializations[index];
                    final isSelected = viewModel.currentSpecialization == spec;
                    return Padding(
                      padding: const EdgeInsets.symmetric(horizontal: 8.0, vertical: 10.0),
                      child: ChoiceChip(
                        label: Text(spec),
                        selected: isSelected,
                        onSelected: (selected) {
                          if (selected) viewModel.setSpecialization(spec);
                        },
                      ),
                    );
                  },
                ),
              ),

              if (viewModel.errorMessage != null)
                Padding(
                  padding: const EdgeInsets.all(8.0),
                  child: Text(viewModel.errorMessage!, style: const TextStyle(color: Colors.red)),
                ),

              Expanded(
                child: viewModel.doctors.isEmpty && viewModel.isLoading
                    ? const Center(child: CircularProgressIndicator())
                    : ListView.builder(
                        controller: _scrollController,
                        itemCount: viewModel.doctors.length + (viewModel.hasMore ? 1 : 0),
                        itemBuilder: (context, index) {
                          if (index == viewModel.doctors.length) {
                            return const Center(
                              child: Padding(
                                padding: EdgeInsets.all(16.0),
                                child: CircularProgressIndicator(),
                              ),
                            );
                          }

                          final doctor = viewModel.doctors[index];
                          return Card(
                            margin: const EdgeInsets.symmetric(horizontal: 16, vertical: 8),
                            child: ListTile(
                              contentPadding: const EdgeInsets.all(16),
                              leading: CircleAvatar(
                                radius: 30,
                                backgroundImage: doctor.imageUrl.isNotEmpty 
                                    ? NetworkImage(doctor.imageUrl) 
                                    : null,
                                child: doctor.imageUrl.isEmpty ? const Icon(Icons.person) : null,
                              ),
                              title: Text(doctor.name, style: const TextStyle(fontWeight: FontWeight.bold)),
                              subtitle: Column(
                                crossAxisAlignment: CrossAxisAlignment.start,
                                children: [
                                  Text(doctor.specialization),
                                  const SizedBox(height: 4),
                                  Text(
                                    doctor.isAvailable ? 'Available' : 'Unavailable',
                                    style: TextStyle(
                                      color: doctor.isAvailable ? Colors.green : Colors.red,
                                      fontWeight: FontWeight.w500,
                                    ),
                                  ),
                                ],
                              ),
                              trailing: const Icon(Icons.arrow_forward_ios),
                              onTap: () {
                                Navigator.push(
                                  context,
                                  MaterialPageRoute(builder: (_) => DoctorDetailsView(doctor: doctor)),
                                );
                              },
                            ),
                          );
                        },
                      ),
              )
            ],
          );
        },
      ),
    );
  }

  @override
  void dispose() {
    _scrollController.dispose();
    super.dispose();
  }
}