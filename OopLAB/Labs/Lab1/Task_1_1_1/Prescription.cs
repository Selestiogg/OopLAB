using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class Prescription
    {
        private readonly string doctorId;
        private readonly DateTime prescriptionDate;

        public string DoctorId
        {
            get { return doctorId; }
        }

        public DateTime PrescriptionDate
        {
            get { return prescriptionDate; }
        }

        public Prescription(string doctorId, DateTime prescriptionDate)
        {
            this.doctorId = doctorId;
            this.prescriptionDate = prescriptionDate;
        }

        private Dictionary<string, Dosage> medications = new Dictionary<string, Dosage>();

        public class Dosage
        {
            private double amount;
            private string frequency;
            private int durationDays;

            public Dosage(double amount, string frequency, int durationDays)
            {
                this.amount = amount;
                this.frequency = frequency;
                this.durationDays = durationDays;
            }

            public double Amount
            {
                get { return amount; }
            }

            public string Frequency
            {
                get { return frequency; }
            }

            public int DurationDays
            {
                get { return durationDays; }
            }
        }

        public class Medicine
        {
            private string name;
            private string activeSubstance;
            private string form;

            public Medicine(string name, string activeSubstance, string form)
            {
                this.name = name;
                this.activeSubstance = activeSubstance;
                this.form = form;
            }

            public string Name
            {
                get { return name; }
            }

            public string ActiveSubstance
            {
                get { return activeSubstance; }
            }

            public string Form
            {
                get { return form; }
            }
        }

        private bool isFilled;

        public bool IsFilled
        {
            get { return isFilled; }
        }

        public bool IsValid
        {
            get
            {
                TimeSpan diff = DateTime.Now - prescriptionDate;
                return diff.TotalDays <= 30;
            }
        }

        public int MedicationCount
        {
            get { return medications.Count; }
        }

        public List<string> GetMedicineNames()
        {
            return new List<string>(medications.Keys);
        }

        public void AddMedication(Medicine medicine, Dosage dosage)
        {
            medications.Add(medicine.Name, dosage);
        }

        public void AddMedication(string medicineName, string dosageDescription)
        {
            Dosage dosage = new Dosage(1, dosageDescription ?? "once", 1);
            medications[medicineName] = dosage;
        }

        public void AddMedication(Medicine medicine, double amount, string frequency)
        {
            Dosage dosage = new Dosage(amount, frequency ?? "once", 1);
            medications[medicine.Name] = dosage;
        }

        public void CheckInteractions()
        {
            if (medications.Count > 5)
            {
                Console.WriteLine("ВНИМАНИЕ: больше 5 лекарств — возможны взаимодействия");
            }

            foreach (var pair in medications)
            {
                if (pair.Value.DurationDays > 30)
                {
                    Console.WriteLine("ВНИМАНИЕ: " + pair.Key +
                                      " — срок приёма больше 30 дней");
                }
            }
        }

        public void MarkAsFilled()
        {
            isFilled = true;
        }

        public override string ToString()
        {
            return "Prescription [doctor=" + doctorId + ", date=" + prescriptionDate.ToShortDateString() +
                   ", medicines=" + string.Join(", ", medications.Keys) + "]";
        }
    }
}
