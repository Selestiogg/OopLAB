using System;
using System.Collections.Generic;
using HospitalSystem.Procedures;

namespace HospitalSystem
{
    public class ProcedureManager
    {
        private Dictionary<string, List<MedicalProcedure>> proceduresByPatient =
            new Dictionary<string, List<MedicalProcedure>>();
        private Dictionary<string, string> departments = new Dictionary<string, string>();
        private Dictionary<string, string> rooms = new Dictionary<string, string>();

        public MedicalProcedure CreateProcedure(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("name is empty");

            return new Treatment(name, "", 100m);
        }

        public MedicalProcedure CreateProcedure(string name, Doctor doctor)
        {
            MedicalProcedure procedure = CreateProcedure(name);

            Treatment treatment = procedure as Treatment;
            if (treatment != null && doctor != null)
                treatment.AssignDoctor(doctor.PersonId);

            return procedure;
        }

        public MedicalProcedure CreateProcedure(string name, Doctor doctor, DateTime scheduledTime)
        {
            MedicalProcedure procedure = CreateProcedure(name, doctor);
            procedure.ScheduledDate = scheduledTime;
            return procedure;
        }

        public MedicalProcedure CreateProcedure(string procedureType, Patient patient)
        {
            if (string.IsNullOrWhiteSpace(procedureType))
                throw new ArgumentException("procedureType is empty");
            if (patient == null)
                throw new ArgumentException("patient is null");

            string id = patient.PersonId;

            switch (procedureType.ToLowerInvariant())
            {
                case "lab":
                    return new Procedures.LabTest("Lab test", id, 500m, "Blood", "");
                case "imaging":
                    return new ImagingProcedure("Imaging study", id, 2000m, "Imaging", "XRay", "chest", "");
                case "surgery":
                    return new Surgery("Surgery", id, 30000m, "General", 60, "general");
                case "therapy":
                    return new PhysicalTherapy("Physical therapy", id, 1000m, 5, 45);
                case "vaccination":
                    return new Vaccination("Vaccination", id, 800m, "18+", "yearly",
                                           "Flu vaccine", "BioPharm", 1);
                case "screening":
                    return new Screening("Screening", id, 600m, "40+", "yearly",
                                         "Cardiac", "Heart disease");
                default:
                    return new Treatment(procedureType, id, 100m);
            }
        }

        public MedicalProcedure CreateProcedure(string procedureType, Patient patient,
                                                string departmentName, DateTime scheduledTime)
        {
            MedicalProcedure procedure = CreateProcedure(procedureType, patient);
            procedure.ScheduledDate = scheduledTime;

            if (!string.IsNullOrWhiteSpace(departmentName))
                departments[procedure.ProcedureId] = departmentName;

            return procedure;
        }

        public string GetDepartment(string procedureId)
        {
            if (procedureId != null && departments.ContainsKey(procedureId))
                return departments[procedureId];

            return "not assigned";
        }

        public string GetRoom(string procedureId)
        {
            if (procedureId != null && rooms.ContainsKey(procedureId))
                return rooms[procedureId];

            return "not assigned";
        }

        public List<MedicalProcedure> GetProcedures(Patient patient)
        {
            if (patient == null || !proceduresByPatient.ContainsKey(patient.PersonId))
                return new List<MedicalProcedure>();

            return new List<MedicalProcedure>(proceduresByPatient[patient.PersonId]);
        }

        public bool Schedule(Patient patient, MedicalProcedure procedure)
        {
            return Schedule(patient, procedure, DateTime.Now.AddHours(1));
        }

        public bool Schedule(Patient patient, MedicalProcedure procedure, DateTime time)
        {
            if (patient == null || procedure == null)
                return false;
            if (time <= DateTime.Now)
                return false;

            if (proceduresByPatient.ContainsKey(patient.PersonId) &&
                proceduresByPatient[patient.PersonId].Contains(procedure))
                return false;

            procedure.ScheduledDate = time;
            Register(patient.PersonId, procedure);
            return true;
        }

        public int Schedule(Patient patient, List<MedicalProcedure> procedures)
        {
            if (patient == null || procedures == null)
                return 0;

            int scheduled = 0;
            foreach (MedicalProcedure procedure in procedures)
            {
                if (Schedule(patient, procedure))
                    scheduled++;
            }

            return scheduled;
        }

        public bool Schedule(Patient patient, MedicalProcedure procedure, Doctor doctor, string roomNumber)
        {
            if (patient == null || procedure == null || doctor == null)
                return false;
            if (string.IsNullOrWhiteSpace(roomNumber))
                return false;

            Treatment treatment = procedure as Treatment;
            if (treatment != null)
                treatment.AssignDoctor(doctor.PersonId);

            if (!Schedule(patient, procedure))
                return false;

            rooms[procedure.ProcedureId] = roomNumber;
            return true;
        }

        public bool Schedule(string patientId, string procedureName, DateTime time)
        {
            if (string.IsNullOrWhiteSpace(patientId) || string.IsNullOrWhiteSpace(procedureName))
                return false;
            if (time <= DateTime.Now)
                return false;

            if (proceduresByPatient.ContainsKey(patientId))
            {
                foreach (MedicalProcedure existing in proceduresByPatient[patientId])
                {
                    if (existing.ProcedureName == procedureName)
                    {
                        existing.ScheduledDate = time;
                        return true;
                    }
                }
            }

            MedicalProcedure created = new Treatment(procedureName, patientId, 100m);
            created.ScheduledDate = time;
            Register(patientId, created);
            return true;
        }

        public virtual bool Process(MedicalProcedure procedure)
        {
            if (procedure == null)
                return false;

            return procedure.Perform();
        }

        public virtual bool Process(MedicalProcedure procedure, Doctor doctor)
        {
            if (procedure == null || doctor == null)
                return false;

            Treatment treatment = procedure as Treatment;
            if (treatment != null && !treatment.HasDoctor)
                treatment.AssignDoctor(doctor.PersonId);

            return Process(procedure);
        }

        public virtual int Process(List<MedicalProcedure> procedures)
        {
            if (procedures == null)
                return 0;

            int processed = 0;
            foreach (MedicalProcedure procedure in procedures)
            {
                if (Process(procedure))
                    processed++;
            }

            return processed;
        }

        private void Register(string patientId, MedicalProcedure procedure)
        {
            if (!proceduresByPatient.ContainsKey(patientId))
                proceduresByPatient[patientId] = new List<MedicalProcedure>();

            proceduresByPatient[patientId].Add(procedure);
        }
    }
}
