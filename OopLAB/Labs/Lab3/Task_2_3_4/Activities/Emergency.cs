using System;

namespace HospitalSystem.Activities
{
    public class Emergency : ClinicalActivity
    {
        private int triageLevel;
        private string chiefComplaint;

        public Emergency(string title, string patientId, string doctorId,
                         int triageLevel, string chiefComplaint)
            : base(title, patientId, doctorId)
        {
            if (triageLevel < 1 || triageLevel > 5)
                throw new ArgumentException("triageLevel 1..5");

            this.triageLevel = triageLevel;
            this.chiefComplaint = chiefComplaint ?? "";
        }

        public Emergency(string title, string patientId, string doctorId, string chiefComplaint)
            : this(title, patientId, doctorId, 3, chiefComplaint)
        {
        }

        public override bool Schedule(DateTime when, string locationId)
        {
            return base.Schedule(DateTime.Now, locationId);
        }

        public sealed override bool Execute()
        {
            bool ok = base.Execute();

            if (ok)
                Console.WriteLine("  [Emergency] Экстренные протоколы: триаж " + triageLevel +
                                  ", стабилизация, жалоба: " + chiefComplaint);

            return ok;
        }

        public override string GenerateReport()
        {
            return base.GenerateReport() +
                   " | Triage: " + triageLevel +
                   " | Complaint: " + chiefComplaint;
        }

        public override int GetPriority()
        {
            return base.GetPriority() + (6 - triageLevel) * 10;
        }
    }
}
