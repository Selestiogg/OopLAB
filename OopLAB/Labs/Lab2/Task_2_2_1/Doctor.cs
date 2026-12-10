using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class Doctor : MedicalStaff
    {
        protected List<string> patients = new List<string>();
        protected List<Appointment> appointments = new List<Appointment>();
        protected Dictionary<string, string> treatmentCourses = new Dictionary<string, string>();

        public Doctor(string firstName, string lastName, DateTime dateOfBirth,
                      string licenseNumber, string specialization, int yearsOfExperience)
            : base(firstName, lastName, dateOfBirth, licenseNumber, specialization, yearsOfExperience)
        {
        }

        public override decimal CalculateSalary()
        {
            return base.CalculateSalary() + patients.Count * 3000m;
        }

        public Prescription Prescribe(string patientId, string medication)
        {
            Prescription prescription =
                new Prescription(licenseNumber, DateTime.Now);

            prescription.AddMedication(medication, "1 раз в день");

            return prescription;
        }

        public string Diagnose(string patientId, string symptoms)
        {
            return "Patient: " + patientId +
                   ", symptoms: " + symptoms +
                   ", preliminary diagnosis created.";
        }

        public bool RequestTests(string patientId, List<string> testTypes)
        {
            return !string.IsNullOrEmpty(patientId)
                && testTypes != null
                && testTypes.Count > 0;
        }

        public void AddPatient(string patientId)
        {
            if (!patients.Contains(patientId))
                patients.Add(patientId);
        }

        public void AssignTreatmentCourse(string patientId, string course)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("patientId is empty");
            if (string.IsNullOrWhiteSpace(course))
                throw new ArgumentException("course is empty");

            treatmentCourses[patientId] = course;
        }

        public override int GetAccessLevel()
        {
            return 3;
        }

        public override List<string> PerformDailyTasks()
        {
            List<string> tasks = base.PerformDailyTasks();
            tasks.Add("Conduct patient rounds");
            tasks.Add("Review test results");
            tasks.Add("Update treatment plans");
            TraceStep("Doctor", tasks);
            return tasks;
        }

        public override bool ProcessPatient(Patient patient)
        {
            if (!base.ProcessPatient(patient))
                return false;

            Console.WriteLine("  [Doctor] Врачебный осмотр пациента " + patient.FullName);
            AddPatient(patient.PersonId);

            string course = "Standard treatment course";
            AssignTreatmentCourse(patient.PersonId, course);
            Console.WriteLine("  [Doctor] Назначено: " + course);
            return true;
        }

        public override string GenerateReport()
        {
            string patientList = patients.Count == 0 ? "none" : string.Join(", ", patients);

            List<string> courses = new List<string>();
            foreach (KeyValuePair<string, string> pair in treatmentCourses)
                courses.Add(pair.Key + ": " + pair.Value);

            string courseList = courses.Count == 0 ? "none" : string.Join("; ", courses);

            return base.GenerateReport() +
                   " | Patients: " + patientList +
                   " | Treatment courses: " + courseList;
        }

        public virtual List<string> ConductRounds()
        {
            List<string> observations = new List<string>();

            foreach (string id in patients)
            {
                string course = treatmentCourses.ContainsKey(id)
                    ? treatmentCourses[id]
                    : "no course assigned";
                observations.Add("Patient " + id + ": condition stable, " + course);
            }

            return observations;
        }

        public sealed override bool SubmitTimesheet()
        {
            base.SubmitTimesheet();

            double total = 0;
            foreach (string id in patients)
            {
                Console.WriteLine("  [Doctor] Пациент " + id + ": 2 ч");
                total += 2;
            }

            Console.WriteLine("  [Doctor] Всего часов по пациентам: " + total);
            return true;
        }
    }
}
