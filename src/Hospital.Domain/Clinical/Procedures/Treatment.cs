using System;

namespace HospitalSystem.Procedures
{
    public class Treatment : MedicalProcedure
    {
        protected string treatingDoctorId = "";

        public Treatment(string procedureName, string patientId, decimal cost)
            : base(procedureName, patientId, cost)
        {
        }

        public bool HasDoctor
        {
            get { return !string.IsNullOrWhiteSpace(treatingDoctorId); }
        }

        public override bool Perform()
        {
            Console.WriteLine("  [Treatment] Perform: " + procedureName);

            if (!ValidatePrerequisites())
                return false;

            if (!HasDoctor)
            {
                Console.WriteLine("  [Treatment] Не назначен лечащий врач");
                return false;
            }

            return base.Perform();
        }

        public override bool RequiresApproval()
        {
            return true;
        }

        public void AssignDoctor(string doctorId)
        {
            if (string.IsNullOrWhiteSpace(doctorId))
                throw new ArgumentException("doctorId is empty");

            treatingDoctorId = doctorId;
        }
    // Лабораторная работа № 2
    }
}
