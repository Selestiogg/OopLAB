using System;
using System.Collections.Generic;

namespace HospitalSystem.Activities
{
    public class MaintenanceActivity : AdministrativeActivity
    {
        private static HashSet<string> equipmentInUse = new HashSet<string>();

        private string equipmentId;
        private string maintenanceType;

        public MaintenanceActivity(string title, string departmentName, string organizer,
                                   string equipmentId, string maintenanceType)
            : base(title, departmentName, organizer)
        {
            this.equipmentId = equipmentId ?? "";
            this.maintenanceType = maintenanceType ?? "";
        }

        public static void MarkEquipmentInUse(string equipmentId)
        {
            equipmentInUse.Add(equipmentId);
        }

        public static void ReleaseEquipment(string equipmentId)
        {
            equipmentInUse.Remove(equipmentId);
        }

        public override bool Schedule(DateTime when, string locationId)
        {
            if (equipmentInUse.Contains(equipmentId))
            {
                Console.WriteLine("  [MaintenanceActivity] Оборудование " + equipmentId + " используется");
                return false;
            }

            return base.Schedule(when, locationId);
        }

        public override bool Execute()
        {
            bool ok = base.Execute();

            if (ok)
                Console.WriteLine("  [MaintenanceActivity] Техническое обслуживание " + equipmentId +
                                  ": " + maintenanceType);

            return ok;
        }
    }
}
