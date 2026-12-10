using System;
using System.Collections.Generic;
using HospitalSystem.Procedures;

namespace HospitalSystem
{
    public class AdvancedProcedureManager : ProcedureManager
    {
        private HashSet<string> unavailableEquipment = new HashSet<string>();

        public void MarkEquipmentUnavailable(string equipmentId)
        {
            if (string.IsNullOrWhiteSpace(equipmentId))
                throw new ArgumentException("equipmentId is empty");

            unavailableEquipment.Add(equipmentId);
        }

        public void MarkEquipmentAvailable(string equipmentId)
        {
            unavailableEquipment.Remove(equipmentId);
        }

        public override bool Process(MedicalProcedure procedure)
        {
            if (procedure == null)
                return false;

            if (!CheckEquipment(procedure))
            {
                Console.WriteLine("  [AdvancedProcedureManager] Оборудование недоступно для " + procedure.ProcedureName);
                return false;
            }

            Console.WriteLine("  [AdvancedProcedureManager] Оборудование проверено: " + procedure.ProcedureName);
            return base.Process(procedure);
        }

        public override bool Process(MedicalProcedure procedure, Doctor doctor)
        {
            if (procedure == null || doctor == null)
                return false;

            if (!CheckQualification(procedure, doctor))
            {
                Console.WriteLine("  [AdvancedProcedureManager] Квалификация врача " + doctor.FullName +
                                  " недостаточна для " + procedure.ProcedureName);
                return false;
            }

            Console.WriteLine("  [AdvancedProcedureManager] Квалификация врача подтверждена: " + doctor.FullName);
            return base.Process(procedure, doctor);
        }

        public sealed override int Process(List<MedicalProcedure> procedures)
        {
            if (procedures == null)
                return 0;

            int ready = 0;
            foreach (MedicalProcedure procedure in procedures)
            {
                if (procedure != null && CheckEquipment(procedure))
                    ready++;
            }

            Console.WriteLine("  [AdvancedProcedureManager] Пакетная проверка: готово " + ready +
                              " из " + procedures.Count);
            return base.Process(procedures);
        }

        public bool Process(MedicalProcedure procedure, Doctor doctor, string roomNumber)
        {
            if (string.IsNullOrWhiteSpace(roomNumber))
                return false;

            Console.WriteLine("  [AdvancedProcedureManager] Процедура в кабинете " + roomNumber);
            return Process(procedure, doctor);
        }

        public bool Process(Surgery surgery, List<string> surgicalTeamIds)
        {
            if (surgery == null || surgicalTeamIds == null || surgicalTeamIds.Count == 0)
                return false;

            foreach (string id in surgicalTeamIds)
                surgery.AddTeamMember(id);

            if (!surgery.PreOperativeCheck())
            {
                Console.WriteLine("  [AdvancedProcedureManager] Предоперационная проверка не пройдена");
                return false;
            }

            Console.WriteLine("  [AdvancedProcedureManager] Бригада " + surgicalTeamIds.Count + " чел. готова");
            return Process(surgery);
        }

        private bool CheckEquipment(MedicalProcedure procedure)
        {
            string required = RequiredEquipment(procedure);
            return required == null || !unavailableEquipment.Contains(required);
        }

        private bool CheckQualification(MedicalProcedure procedure, Doctor doctor)
        {
            if (procedure is Surgery)
                return doctor is Surgeon;

            return true;
        }

        private string RequiredEquipment(MedicalProcedure procedure)
        {
            if (procedure is Surgery) return "operating-room";
            if (procedure is ImagingProcedure) return "imaging-unit";
            if (procedure is Procedures.LabTest) return "lab-analyzer";
            return null;
        }
    }
}
