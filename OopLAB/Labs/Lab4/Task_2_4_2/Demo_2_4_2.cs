using System;

namespace OopLAB.Labs.Lab4.Task_2_4_2
{
    /// <summary>
    /// Demo класс для Задания 2.4.2 - Интерфейсы и множественная реализация
    /// </summary>
    public class Demo_2_4_2
    {
        public static void Run()
        {
            Console.WriteLine("=== Задание 2.4.2: Интерфейсы и множественная реализация ===\n");

            // Демонстрация Patient
            Console.WriteLine("--- Пациент (ISchedulable, IBillable, INotifiable) ---");
            var patient = new Patient("PAT001", "Иван Петров");
            patient.Schedule(DateTime.Now.AddDays(1), "Cabinet-1");
            patient.AddProcedure("Консультация", 1500);
            patient.AddProcedure("УЗИ диагностика", 2000);
            Console.WriteLine(patient.GenerateInvoice());
            patient.SendNotification("Не забудьте о приёме завтра!");
            Console.WriteLine($"Предпочтительные каналы: {string.Join(", ", patient.GetPreferredChannels())}");
            Console.WriteLine();

            // Демонстрация Surgery
            Console.WriteLine("--- Операция (ISchedulable, IBillable, IApprovable, ITreatable, IDocumentable) ---");
            var surgery = new Surgery("SRG001", "PAT002", "Аппендэктомия");
            surgery.Schedule(DateTime.Now.AddDays(3), "OR-1");
            surgery.AddTeamMember("DOC-surgeon");
            surgery.AddTeamMember("DOC-anesthesia");
            surgery.RequestApproval("DOC-chief");
            surgery.Approve("DOC-chief", "Все условия соблюдены");
            surgery.Treat("PAT002");
            surgery.AttachDocument("SR-surgical-report-001");
            Console.WriteLine(surgery.GenerateInvoice());
            Console.WriteLine($"Статус одобрения: {surgery.GetApprovalStatus()}");
            Console.WriteLine($"Прикреплённые документы: {string.Join(", ", surgery.GetAttachedDocuments())}");
            Console.WriteLine();

            // Демонстрация Consultation
            Console.WriteLine("--- Консультация (ISchedulable, IBillable, IDiagnosable, IPrescribable, INotifiable) ---");
            var consultation = new Consultation("CONS001", "DOC-cardiologist", "PAT003");
            consultation.Schedule(DateTime.Now.AddDays(2), "Cabinet-2");
            consultation.Diagnose("PAT003");
            var prescription = consultation.Prescribe("PAT003", "Аспирин 100mg");
            consultation.ValidatePrescription(prescription);
            Console.WriteLine(consultation.GenerateInvoice());
            Console.WriteLine($"Результаты диагностики: {string.Join(", ", consultation.GetResults())}");
            consultation.SendNotification("Явитесь в назначенное время!");
            Console.WriteLine();

            // Демонстрация ICUBed
            Console.WriteLine("--- ICU кровать (ISchedulable, IBillable, IMonitorable, IApprovable, INotifiable) ---");
            var icuBed = new ICUBed(301);
            icuBed.RequestApproval("DOC-ICU-chief");
            icuBed.Approve("DOC-ICU-chief", "Кровать готова");
            icuBed.StartMonitoring("PAT004");
            Console.WriteLine(icuBed.GenerateInvoice());
            Console.WriteLine("Текущие показания:");
            foreach (var reading in icuBed.GetCurrentReadings())
            {
                Console.WriteLine($"  {reading.Key}: {reading.Value:F2}");
            }
            icuBed.SendNotification("Пациент стабилен");
            icuBed.StopMonitoring("PAT004");
            Console.WriteLine();

            // Демонстрация явной реализации интерфейсов
            Console.WriteLine("--- Явная реализация интерфейсов (EmergencyProcedure) ---");
            var emergency = new EmergencyProcedure("EMRG001", "PAT005");
            emergency.DemonstrateDualSchedule();

            Console.WriteLine("=== Завершение демонстрации ===");
        }
    }
}
