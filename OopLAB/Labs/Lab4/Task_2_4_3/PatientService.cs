using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_3
{
    /// <summary>
    /// Сервис пациентов - реализует MedicalService<Patient> и INotifiable и IMedicalEntity
    /// </summary>
    public class PatientService : MedicalService<Patient>, INotifiable, IMedicalEntity
    {
        private string _patientFirstName;
        private string _patientLastName;
        private string _patientEmail;
        private string _id;
        private DateTime _createdAt;
        private DateTime _modifiedAt;

        public string Id => _id;
        public DateTime CreatedAt => _createdAt;
        public DateTime ModifiedAt => _modifiedAt;

        public PatientService(string firstName, string lastName, string email)
        {
            _patientFirstName = firstName;
            _patientLastName = lastName;
            _patientEmail = email;
            _id = $"SVC-{Guid.NewGuid().ToString().Substring(0, 8)}";
            _createdAt = DateTime.Now;
            _modifiedAt = DateTime.Now;
        }

        public void RecordChange(string user, string action)
        {
            _modifiedAt = DateTime.Now;
            Console.WriteLine($"[AUDIT] {DateTime.Now:g} - Пользователь: {user}, Действие: {action}, Сервис: {_id}");
        }

        // ===== Реализация MedicalService<Patient> =====

        protected override bool OnBeforeExecute()
        {
            Console.WriteLine($"  Проверка данных пациента: {_patientFirstName} {_patientLastName}");
            if (string.IsNullOrEmpty(_patientFirstName) || string.IsNullOrEmpty(_patientLastName))
            {
                Console.WriteLine("  Ошибка: Недостаточно данных пациента");
                return false;
            }
            return true;
        }

        public override Patient Execute()
        {
            var patient = new Patient(_patientFirstName, _patientLastName, _patientEmail);
            Console.WriteLine($"  Пациент создан: {patient.GetFullName()}");
            return patient;
        }

        protected override void OnAfterExecute(Patient result)
        {
            if (result != null)
            {
                result.SendNotification("Вы зарегистрированы в системе. Сервис завершён.");
            }
        }

        // ===== Реализация INotifiable =====

        public void SendNotification(string message)
        {
            Console.WriteLine($"[SERVICE NOTIFICATION] {message} для пациента {_patientFirstName}");
        }

        public List<string> GetPreferredChannels()
        {
            return new List<string> { "Email", "SMS" };
        }
    }
}
