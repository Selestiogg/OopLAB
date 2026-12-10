using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_1
{
    /// <summary>
    /// Demo класс для Задания 2.4.1 - Абстрактные классы и инкапсуляция
    /// </summary>
    public class Demo_2_4_1
    {
        public static void Run()
        {
            Console.WriteLine("=== Задание 2.4.1: Абстрактные классы и инкапсуляция ===\n");

            // Демонстрация MedicalCertificate
            Console.WriteLine("--- Медицинский сертификат ---");
            var cert = new MedicalCertificate("Справка о здоровье", "DOC001");
            Console.WriteLine($"ID: {cert.GetId()}");
            Console.WriteLine($"Тип: {cert.EntityType}");
            Console.WriteLine($"Валидация: {cert.Validate()}");
            cert.Sign("DOC001");
            cert.SaveEntity();
            Console.WriteLine($"Статус: {cert.GetStatus()}");
            Console.WriteLine($"Метаданные: {string.Join(", ", cert.GetMetadata())}");
            Console.WriteLine();

            // Демонстрация DischargeReport
            Console.WriteLine("--- Выписной отчёт ---");
            var dischargeReport = new DischargeReport("PAT001", DateTime.Now.AddDays(-5), DateTime.Now, "Успешное выздоровление");
            Console.WriteLine($"ID: {dischargeReport.GetId()}");
            Console.WriteLine($"Тип: {dischargeReport.EntityType}");
            Console.WriteLine($"Пациент: {dischargeReport.GetPatientId()}");
            Console.WriteLine($"Валидация: {dischargeReport.Validate()}");
            dischargeReport.Sign("DOC002");
            dischargeReport.SaveEntity();
            dischargeReport.Archive();
            Console.WriteLine();

            // Демонстрация SurgicalReport
            Console.WriteLine("--- Хирургический отчёт ---");
            var surgicalReport = new SurgicalReport("Аппендэктомия", "DOC003", 90, "Нет осложнений");
            surgicalReport.AddAssistant("NURSE001");
            surgicalReport.AddAssistant("NURSE002");
            Console.WriteLine($"ID: {surgicalReport.GetId()}");
            Console.WriteLine($"Тип: {surgicalReport.EntityType}");
            Console.WriteLine($"Операция: {surgicalReport.GetSurgeryType()}");
            Console.WriteLine($"Хирург: {surgicalReport.GetSurgeonId()}");
            Console.WriteLine($"Длительность: {surgicalReport.GetDurationMinutes()} минут");
            Console.WriteLine($"Ассистенты: {string.Join(", ", surgicalReport.GetAssistants())}");
            Console.WriteLine($"Валидация: {surgicalReport.Validate()}");
            surgicalReport.Sign("DOC003");
            surgicalReport.Sign("DOC004");
            surgicalReport.SaveEntity();
            Console.WriteLine();

            // Демонстрация LabReport
            Console.WriteLine("--- Лабораторный отчёт ---");
            var labReport = new LabReport("TECH001");
            labReport.AddTestResult("Гемоглобин", "150 г/л");
            labReport.AddTestResult("Эритроциты", "4.5 млн/мкл");
            Console.WriteLine($"ID: {labReport.GetId()}");
            Console.WriteLine($"Тип: {labReport.EntityType}");
            Console.WriteLine($"Лаборант: {labReport.GetLabTechnicianId()}");
            Console.WriteLine($"Результаты тестов:");
            foreach (var result in labReport.GetTestResults())
            {
                Console.WriteLine($"  {result.Key}: {result.Value}");
            }
            Console.WriteLine($"Валидация: {labReport.Validate()}");
            labReport.Sign("TECH001");
            labReport.Sign("DOC005");
            labReport.SaveEntity();
            Console.WriteLine($"Врач-рецензент: {labReport.GetReviewingDoctorId()}");
            Console.WriteLine();

            Console.WriteLine("=== Завершение демонстрации ===");
        }
    }
}
