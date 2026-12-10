using System;

namespace HospitalSystem
{
    public class Nurse : MedicalStaff
    {
        protected string assignedWard;
        protected string shift;

        public Nurse(string firstName, string lastName, DateTime dateOfBirth,
                     string licenseNumber, string specialization, int yearsOfExperience,
                     string assignedWard, string shift)
            : base(firstName, lastName, dateOfBirth, licenseNumber, specialization, yearsOfExperience)
        {
            this.assignedWard = assignedWard;
            this.shift = shift;
        }

        public override decimal CalculateSalary()
        {
            Console.WriteLine("  [Nurse] CalculateSalary: вызываем base (MedicalStaff)");
            decimal baseSalary = base.CalculateSalary();

            decimal shiftBonus = shift == "night" ? 5000m : 2000m;
            Console.WriteLine("  [Nurse] надбавка за смену (" + shift + ") = " + shiftBonus);
            return baseSalary + shiftBonus;
        }

        public bool AdministerMedication(string patientId, string medication)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("patientId is empty");
            if (string.IsNullOrWhiteSpace(medication))
                throw new ArgumentException("medication is empty");

            Console.WriteLine("Медсестра " + FullName + " ввела " + medication + " пациенту " + patientId);
            return true;
        }

        public bool RecordVitals(string patientId, MedicalRecord.VitalSigns vitals)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("patientId is empty");
            if (vitals == null)
                return false;

            Console.WriteLine("Показатели пациента " + patientId + " записаны, в норме: " + vitals.IsNormal);
            return true;
        }
    // Лабораторная работа № 2
    }
}
