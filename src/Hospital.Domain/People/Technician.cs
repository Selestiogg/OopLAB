using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class Technician : MedicalStaff
    {
        private List<string> equipment = new List<string>();
        private List<string> certifications = new List<string>();

        public Technician(string firstName, string lastName, DateTime dateOfBirth,
                          string licenseNumber, string specialization, int yearsOfExperience)
            : base(firstName, lastName, dateOfBirth, licenseNumber, specialization, yearsOfExperience)
        {
        }

        public override decimal CalculateSalary()
        {
            return base.CalculateSalary() + certifications.Count * 1500m;
        }

        public void AddEquipment(string equipmentId)
        {
            if (string.IsNullOrWhiteSpace(equipmentId))
                throw new ArgumentException("equipmentId is empty");

            if (!equipment.Contains(equipmentId))
                equipment.Add(equipmentId);
        }

        public void AddCertification(string certification)
        {
            if (string.IsNullOrWhiteSpace(certification))
                throw new ArgumentException("certification is empty");

            certifications.Add(certification);
        }

        public bool OperateEquipment(string equipmentId)
        {
            if (string.IsNullOrWhiteSpace(equipmentId))
                throw new ArgumentException("equipmentId is empty");

            return equipment.Contains(equipmentId);
        }
    // Лабораторная работа № 2
    }
}
