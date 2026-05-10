class Doctor {
  final int id;
  final String name;
  final String specialization;
  final String imageUrl;
  final bool isAvailable;
  final String description;

  Doctor({
    required this.id,
    required this.name,
    required this.specialization,
    required this.imageUrl,
    required this.isAvailable,
    required this.description,
  });

  factory Doctor.fromJson(Map<String, dynamic> json) {
    return Doctor(
      id: json['id'],
      name: json['name'] ?? '',
      specialization: json['specialization'] ?? '',
      imageUrl: json['imageUrl'] ?? '',
      isAvailable: json['isAvailable'] ?? false,
      description: json['description'] ?? '',
    );
  }
}