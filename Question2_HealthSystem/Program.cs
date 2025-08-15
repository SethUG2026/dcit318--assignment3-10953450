using System;
using System.Collections.Generic;
using Question2_HealthSystem.Models;
using Question2_HealthSystem.Repository;

namespace Question2_HealthSystem
{
    public class HealthSystemApp
    {
        private Repository<Patient> _patientRepo = new Repository<Patient>();
        private Repository<Prescription> _prescriptionRepo = new Repository<Prescription>();
        private Dictionary<int, List<Prescription>> _prescriptionMap = new Dictionary<int, List<Prescription>>();

        public void SeedData()
        {
            _patientRepo.Add(new Patient(1, "Alice Smith", 28, "Female"));
            _patientRepo.Add(new Patient(2, "Kwame Mensah", 35, "Male"));
            _patientRepo.Add(new Patient(3, "John Doe", 42, "Male"));

            _prescriptionRepo.Add(new Prescription(101, 1, "Amoxicillin", DateTime.Today.AddDays(-7)));
            _prescriptionRepo.Add(new Prescription(102, 2, "Paracetamol", DateTime.Today.AddDays(-3)));
            _prescriptionRepo.Add(new Prescription(103, 1, "Ibuprofen", DateTime.Today));
            _prescriptionRepo.Add(new Prescription(104, 3, "Cetirizine", DateTime.Today.AddDays(-1)));
            _prescriptionRepo.Add(new Prescription(105, 2, "Vitamin C", DateTime.Today.AddDays(-5)));
        }

        public void BuildPrescriptionMap()
        {
            _prescriptionMap.Clear();
            foreach (var rx in _prescriptionRepo.GetAll())
            {
                if (!_prescriptionMap.ContainsKey(rx.PatientId))
                    _prescriptionMap[rx.PatientId] = new List<Prescription>();
                _prescriptionMap[rx.PatientId].Add(rx);
            }
        }

        public void PrintAllPatients()
        {
            Console.WriteLine("=== All Patients ===");
            foreach (var p in _patientRepo.GetAll())
                Console.WriteLine(p);
        }

        public List<Prescription> GetPrescriptionsByPatientId(int patientId)
        {
            return _prescriptionMap.ContainsKey(patientId) ? new List<Prescription>(_prescriptionMap[patientId]) : new List<Prescription>();
        }

        public void PrintPrescriptionsForPatient(int id)
        {
            Console.WriteLine($"=== Prescriptions for PatientId {id} ===");
            var list = GetPrescriptionsByPatientId(id);
            if (list.Count == 0) Console.WriteLine("No prescriptions found.");
            foreach (var rx in list) Console.WriteLine(rx);
        }

        public static void Main()
        {
            var app = new HealthSystemApp();
            app.SeedData();
            app.BuildPrescriptionMap();
            app.PrintAllPatients();
            app.PrintPrescriptionsForPatient(1);
        }
    }
}
