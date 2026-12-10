using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class MedicationManager
    {
        private const string ManagerId = "MedicationManager";

        private Dictionary<string, List<Prescription>> prescriptionsByPatient =
            new Dictionary<string, List<Prescription>>();

        private string[][] conflictPairs = new string[][]
        {
            new string[] { "Aspirin", "Warfarin" },
            new string[] { "Ibuprofen", "Aspirin" },
            new string[] { "Paracetamol", "Alcohol" }
        };

        public Prescription Prescribe(Patient patient, Prescription.Medicine medicine)
        {
            return Prescribe(patient, medicine, new Prescription.Dosage(1, "once a day", 7));
        }

        public Prescription Prescribe(Patient patient, Prescription.Medicine medicine,
                                      Prescription.Dosage dosage)
        {
            if (patient == null)
                throw new ArgumentException("patient is null");
            if (medicine == null)
                throw new ArgumentException("medicine is null");
            if (dosage == null)
                throw new ArgumentException("dosage is null");

            if (CheckInteractions(patient, medicine))
                Console.WriteLine("  [MedicationManager] Внимание: возможное взаимодействие для " + medicine.Name);

            Prescription prescription = new Prescription(ManagerId, DateTime.Now);
            prescription.AddMedication(medicine, dosage);
            Register(patient.PersonId, prescription);
            return prescription;
        }

        public Prescription Prescribe(Patient patient, List<Prescription.Medicine> medicines, int durationDays)
        {
            if (patient == null)
                throw new ArgumentException("patient is null");
            if (medicines == null || medicines.Count == 0)
                throw new ArgumentException("medicines is empty");
            if (durationDays <= 0)
                throw new ArgumentException("durationDays must be > 0");

            List<string> conflicts = CheckInteractions(patient, medicines);
            foreach (string conflict in conflicts)
                Console.WriteLine("  [MedicationManager] Конфликт: " + conflict);

            Prescription prescription = new Prescription(ManagerId, DateTime.Now);
            Prescription.Dosage dosage = new Prescription.Dosage(1, "once a day", durationDays);
            List<string> added = new List<string>();

            foreach (Prescription.Medicine medicine in medicines)
            {
                if (medicine == null || added.Contains(medicine.Name))
                    continue;

                prescription.AddMedication(medicine, dosage);
                added.Add(medicine.Name);
            }

            Register(patient.PersonId, prescription);
            return prescription;
        }

        public Prescription Prescribe(Prescription existingPrescription, Prescription.Medicine additionalMedicine)
        {
            if (existingPrescription == null)
                throw new ArgumentException("existingPrescription is null");
            if (additionalMedicine == null)
                throw new ArgumentException("additionalMedicine is null");

            if (existingPrescription.GetMedicineNames().Contains(additionalMedicine.Name))
                return existingPrescription;

            existingPrescription.AddMedication(additionalMedicine, new Prescription.Dosage(1, "once a day", 7));
            return existingPrescription;
        }

        public Prescription Prescribe(Patient patient, string medicineName, double amount, string frequency)
        {
            if (string.IsNullOrWhiteSpace(medicineName))
                throw new ArgumentException("medicineName is empty");

            Prescription.Medicine medicine = new Prescription.Medicine(medicineName, medicineName, "tablet");
            Prescription.Dosage dosage = new Prescription.Dosage(amount, frequency, 7);
            return Prescribe(patient, medicine, dosage);
        }

        public bool CheckInteractions(Patient patient, Prescription.Medicine medicine)
        {
            List<Prescription.Medicine> single = new List<Prescription.Medicine> { medicine };
            return CheckInteractions(patient, single).Count > 0;
        }

        public List<string> CheckInteractions(Patient patient, List<Prescription.Medicine> medicines)
        {
            List<string> conflicts = new List<string>();
            if (patient == null || medicines == null)
                return conflicts;

            List<string> newNames = new List<string>();
            foreach (Prescription.Medicine medicine in medicines)
            {
                if (medicine != null)
                    newNames.Add(medicine.Name);
            }

            List<string> allNames = new List<string>(newNames);
            foreach (Prescription active in GetActivePrescriptions(patient))
                allNames.AddRange(active.GetMedicineNames());

            foreach (string[] pair in conflictPairs)
            {
                bool relevant = newNames.Contains(pair[0]) || newNames.Contains(pair[1]);
                if (relevant && allNames.Contains(pair[0]) && allNames.Contains(pair[1]))
                    conflicts.Add(pair[0] + " + " + pair[1]);
            }

            return conflicts;
        }

        public bool CheckInteractions(Prescription prescription)
        {
            if (prescription == null)
                return false;

            List<string> names = prescription.GetMedicineNames();
            foreach (string[] pair in conflictPairs)
            {
                if (names.Contains(pair[0]) && names.Contains(pair[1]))
                    return true;
            }

            return false;
        }

        public List<Prescription> GetActivePrescriptions(Patient patient)
        {
            List<Prescription> active = new List<Prescription>();
            if (patient == null || !prescriptionsByPatient.ContainsKey(patient.PersonId))
                return active;

            foreach (Prescription prescription in prescriptionsByPatient[patient.PersonId])
            {
                if (prescription.IsValid)
                    active.Add(prescription);
            }

            return active;
        }

        private void Register(string patientId, Prescription prescription)
        {
            if (!prescriptionsByPatient.ContainsKey(patientId))
                prescriptionsByPatient[patientId] = new List<Prescription>();

            prescriptionsByPatient[patientId].Add(prescription);
        }
    }
}
