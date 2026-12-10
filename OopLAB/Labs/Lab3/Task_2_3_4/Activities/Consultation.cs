using System;

namespace HospitalSystem.Activities
{
    public class Consultation : ClinicalActivity
    {
        private string consultationType;
        private string referralId;

        public Consultation(string title, string patientId, string doctorId,
                            string consultationType, string referralId)
            : base(title, patientId, doctorId)
        {
            this.consultationType = consultationType ?? "";
            this.referralId = referralId ?? "";
        }

        public Consultation(string title, string patientId, string doctorId, string consultationType)
            : this(title, patientId, doctorId, consultationType, "")
        {
        }

        public override bool Execute()
        {
            bool ok = base.Execute();

            if (ok)
                Console.WriteLine("  [Consultation] Консультация (" + consultationType +
                                  "): сбор жалоб, осмотр, рекомендации");

            return ok;
        }

        public override string GetClinicalNotes()
        {
            return base.GetClinicalNotes() +
                   " | Consultation: " + consultationType +
                   ", referral: " + referralId;
        }
    }
}
