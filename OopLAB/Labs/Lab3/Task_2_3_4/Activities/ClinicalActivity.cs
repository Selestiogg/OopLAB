using System;
using System.Collections.Generic;

namespace HospitalSystem.Activities
{
    public class ClinicalActivity : HospitalActivity
    {
        private static HashSet<string> unavailableDoctors = new HashSet<string>();

        protected string patientId;
        protected string doctorId;

        public ClinicalActivity(string title, string patientId, string doctorId)
            : base(title)
        {
            this.patientId = patientId ?? "";
            this.doctorId = doctorId ?? "";
        }

        public ClinicalActivity(string title)
            : this(title, "", "")
        {
        }

        public string PatientId
        {
            get { return patientId; }
        }

        public string DoctorId
        {
            get { return doctorId; }
        }

        public static void MarkDoctorUnavailable(string doctorId)
        {
            unavailableDoctors.Add(doctorId);
        }

        public static void MarkDoctorAvailable(string doctorId)
        {
            unavailableDoctors.Remove(doctorId);
        }

        private bool IsDoctorAvailable()
        {
            return !string.IsNullOrWhiteSpace(doctorId) && !unavailableDoctors.Contains(doctorId);
        }

        public override bool Schedule(DateTime when, string locationId)
        {
            if (!IsDoctorAvailable())
            {
                Console.WriteLine("  [ClinicalActivity] Врач '" + doctorId + "' недоступен");
                return false;
            }

            return base.Schedule(when, locationId);
        }

        public override string GenerateReport()
        {
            return base.GenerateReport() + " | Patient: " + patientId + " | Doctor: " + doctorId;
        }

        public override int GetPriority()
        {
            return base.GetPriority() + 1;
        }

        public virtual string GetClinicalNotes()
        {
            return "Clinical notes for patient " + patientId;
        }

        public virtual bool RequiresApproval()
        {
            return false;
        }
    }
}
