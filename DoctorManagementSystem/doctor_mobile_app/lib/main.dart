import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import 'core/constants/theme_constants.dart';
import 'viewmodels/auth_viewmodel.dart';
import 'viewmodels/home_viewmodel.dart';
import 'viewmodels/booking_viewmodel.dart';
import 'views/auth/login_view.dart';

void main() {
  runApp(
    MultiProvider(
      providers: [
        ChangeNotifierProvider(create: (_) => AuthViewModel()),
        ChangeNotifierProvider(create: (_) => HomeViewModel()),
        ChangeNotifierProvider(create: (_) => BookingViewModel()),
      ],
      child: const DoctorApp(),
    ),
  );
}

class DoctorApp extends StatelessWidget {
  const DoctorApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'Doctor Management',
      debugShowCheckedModeBanner: false,
      theme: ThemeConstants.lightTheme,
      home: const LoginView(),
    );
  }
}