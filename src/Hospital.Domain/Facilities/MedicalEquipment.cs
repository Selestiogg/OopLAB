using System;

namespace HospitalSystem
{
    public class MedicalEquipment
    {
        public enum EquipmentStatus
        {
            Available,
            InUse,
            UnderMaintenance,
            OutOfService
        }

        public enum EquipmentType
        {
            Diagnostic,
            Surgical,
            Monitoring,
            Imaging
        }

        public const int MAINTENANCE_INTERVAL_DAYS = 30;

        private string equipmentId;
        private EquipmentType type;
        private DateTime lastMaintenanceDate;
        private EquipmentStatus status;

        public string EquipmentId
        {
            get { return equipmentId; }
        }

        public EquipmentType Type
        {
            get { return type; }
        }

        public DateTime LastMaintenanceDate
        {
            get { return lastMaintenanceDate; }
        }

        public EquipmentStatus Status
        {
            get { return status; }
        }

        public bool NeedsMaintenanceCheck
        {
            get
            {
                TimeSpan diff = DateTime.Now - lastMaintenanceDate;
                return diff.TotalDays > MAINTENANCE_INTERVAL_DAYS;
            }
        }

        public MedicalEquipment(string equipmentId, EquipmentType type,
                                DateTime lastMaintenanceDate)
        {
            if (string.IsNullOrWhiteSpace(equipmentId))
                throw new ArgumentException("equipmentId is empty");

            this.equipmentId = equipmentId;
            this.type = type;
            this.lastMaintenanceDate = lastMaintenanceDate;
            this.status = EquipmentStatus.Available;
        }

        public void ScheduleMaintenance(DateTime date)
        {
            if (date < DateTime.Now)
                throw new ArgumentException("date is in the past");

            lastMaintenanceDate = date;
            status = EquipmentStatus.UnderMaintenance;
        }

        public void RecordUsage(string notes)
        {
            if (string.IsNullOrWhiteSpace(notes))
                throw new ArgumentException("notes is empty");

            status = EquipmentStatus.InUse;
            Console.WriteLine("Equipment used: " + notes);
        }

        public bool CheckAvailability()
        {
            return status == EquipmentStatus.Available;
        }
    // Лабораторная работа № 1
    }
}
