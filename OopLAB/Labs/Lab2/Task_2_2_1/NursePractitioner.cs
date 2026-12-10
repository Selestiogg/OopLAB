using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class NursePractitioner : RegisteredNurse
    {
        private bool prescriptionAuthority;

        public NursePractitioner(string firstName, string lastName, DateTime dateOfBirth,
                                 string licenseNumber, string specialization, int yearsOfExperience,
                                 string assignedWard, string shift, string registrationNumber,
                                 bool prescriptionAuthority)
            : base(firstName, lastName, dateOfBirth, licenseNumber, specialization,
                   yearsOfExperience, assignedWard, shift, registrationNumber)
        {
            this.prescriptionAuthority = prescriptionAuthority;
        }

        public override decimal CalculateSalary()
        {
            Console.WriteLine("  [NursePractitioner] CalculateSalary: вызываем base (RegisteredNurse)");
            decimal baseSalary = base.CalculateSalary();

            Console.WriteLine("  [NursePractitioner] надбавка практикующей медсестры = 7000");
            return baseSalary + 7000m;
        }

        public override int GetAccessLevel()
        {
            return 3;
        }

        public override List<string> PerformDailyTasks()
        {
            List<string> tasks = base.PerformDailyTasks();
            tasks.Add("Independent patient consultations");
            tasks.Add("Manage prescriptions");
            TraceStep("NursePractitioner", tasks);
            return tasks;
        }

        public sealed override bool ProcessPatient(Patient patient)
        {
            if (!base.ProcessPatient(patient))
                return false;

            Console.WriteLine("  [NursePractitioner] Назначение рецепта пациенту " + patient.FullName);
            return PrescribeMedication(patient.PersonId, "Ibuprofen");
        }

        public bool PrescribeMedication(string patientId, string medication)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("patientId is empty");
            if (string.IsNullOrWhiteSpace(medication))
                throw new ArgumentException("medication is empty");

            if (!prescriptionAuthority)
            {
                Console.WriteLine("Нет права выписывать лекарства");
                return false;
            }

            Console.WriteLine("Назначено " + medication + " пациенту " + patientId);
            return true;
        }
    }
}
