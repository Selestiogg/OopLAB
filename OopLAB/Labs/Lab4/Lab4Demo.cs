using System;
using System.Collections.Generic;
using OopLAB.Labs.Lab4.Task_2_4_1;
using OopLAB.Labs.Lab4.Task_2_4_2;
using OopLAB.Labs.Lab4.Task_2_4_3;

namespace OopLAB.Labs.Lab4
{
    public class Lab4Demo
    {
        public static void Run()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           ЛАБОРАТОРНАЯ РАБОТА 4: ИНКАПСУЛЯЦИЯ         ║");
            Console.WriteLine("║                    Вариант 2                           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            while (true)
            {
                Console.WriteLine("\n=== ВЫБЕРИТЕ ЗАДАНИЕ ===");
                Console.WriteLine("1. Задание 2.4.1 - Абстрактные классы");
                Console.WriteLine("2. Задание 2.4.2 - Интерфейсы");
                Console.WriteLine("3. Задание 2.4.3 - Комбинация абстрактных классов и интерфейсов");
                Console.WriteLine("4. Запустить все задания");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        RunTask_2_4_1();
                        break;
                    case "2":
                        Console.Clear();
                        RunTask_2_4_2();
                        break;
                    case "3":
                        Console.Clear();
                        RunTask_2_4_3();
                        break;
                    case "4":
                        Console.Clear();
                        RunTask_2_4_1();
                        Console.WriteLine("\n\n");
                        RunTask_2_4_2();
                        Console.WriteLine("\n\n");
                        RunTask_2_4_3();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }

                Console.WriteLine("\nНажмите Enter для продолжения...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        private static void RunTask_2_4_1()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║    ЗАДАНИЕ 2.4.1: АБСТРАКТНЫЕ КЛАССЫ И ИНКАПСУЛЯЦИЯ   ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            // Демонстрация абстрактных классов
            Console.WriteLine("--- Абстрактные классы ---");
            Console.WriteLine("// new MedicalEntity() - ОШИБКА: не можно инстанцировать абстрактный класс");
            Console.WriteLine("// new ClinicalDocument() - ОШИБКА: не можно инстанцировать абстрактный класс");
            Console.WriteLine("// new ClinicalRecord() - ОШИБКА: не можно инстанцировать абстрактный класс\n");

            // ===== ЦЕПОЧКА 1: MedicalEntity -> ClinicalDocument -> конкретные классы =====
            Console.WriteLine("=== Цепочка 1: MedicalEntity -> ClinicalDocument -> конкретные классы ===\n");

            Console.WriteLine("--- MedicalCertificate ---");
            var cert = new MedicalCertificate("Справка о здоровье", "DOC001");
            Console.WriteLine($"ID: {cert.GetId()}, Тип: {cert.EntityType}");
            cert.Sign("DOC001");
            cert.SaveEntity();
            Console.WriteLine();

            Console.WriteLine("--- DischargeReport ---");
            var discharge = new DischargeReport("PAT001", DateTime.Now.AddDays(-5), DateTime.Now, "Выздоровление");
            Console.WriteLine($"ID: {discharge.GetId()}, Тип: {discharge.EntityType}");
            discharge.Sign("DOC002");
            discharge.SaveEntity();
            discharge.Archive();
            Console.WriteLine();

            Console.WriteLine("--- SurgicalReport ---");
            var surgery = new SurgicalReport("Аппендэктомия", "DOC003", 90);
            surgery.AddAssistant("NURSE001");
            Console.WriteLine($"ID: {surgery.GetId()}, Тип: {surgery.EntityType}");
            surgery.Sign("DOC003");
            surgery.SaveEntity();
            Console.WriteLine();

            Console.WriteLine("--- LabReport ---");
            var lab = new LabReport("TECH001");
            lab.AddTestResult("Гемоглобин", "150 г/л");
            Console.WriteLine($"ID: {lab.GetId()}, Тип: {lab.EntityType}");
            lab.Sign("TECH001");
            lab.Sign("DOC005");
            lab.SaveEntity();
            Console.WriteLine();

            // ===== ЦЕПОЧКА 2: ClinicalRecord -> ClinicalObservation -> NursingNote =====
            Console.WriteLine("=== Цепочка 2: ClinicalRecord -> ClinicalObservation -> NursingNote ===\n");

            Console.WriteLine("--- NursingNote с ExecuteWorkflow ---");
            var nursing = new NursingNote("PAT002", "NURSE-001", "Night Shift");
            nursing.RecordObservation("Пациент спит спокойно");
            nursing.RecordObservation("Давление в норме");
            nursing.RecordObservation("Нет осложнений");
            Console.WriteLine($"Сводка: {nursing.GetSummary()}");
            nursing.ExecuteWorkflow();
            Console.WriteLine();
        }

        private static void RunTask_2_4_2()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║         ЗАДАНИЕ 2.4.2: ИНТЕРФЕЙСЫ И ПОЛИМОРФИЗМ       ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            // Демонстрация множественной реализации интерфейсов
            Console.WriteLine("=== Множественная реализация интерфейсов ===\n");

            Console.WriteLine("--- Surgery через разные интерфейсы ---");
            var surgery = new Task_2_4_2.Surgery("SRG001", "PAT002", "Аппендэктомия");

            Task_2_4_2.ISchedulable schedulable = surgery;
            schedulable.Schedule(DateTime.Now.AddDays(3), "OR-2");

            Task_2_4_2.IApprovable approvable = surgery;
            approvable.RequestApproval("DOC-chief");

            Task_2_4_2.IBillable billable = surgery;
            Console.WriteLine($"Стоимость: {billable.CalculateCost():C}");
            Console.WriteLine();

            // Демонстрация полиморфизма через List<IBillable>
            Console.WriteLine("--- Полиморфизм: List<IBillable> ---");
            var billableList = new List<Task_2_4_2.IBillable>();

            var patient = new Task_2_4_2.PatientConsultation("PAT003", "Иван");
            patient.AddProcedure("Консультация", 1500);
            patient.AddProcedure("УЗИ", 2000);
            billableList.Add(patient);

            var surgery2 = new Task_2_4_2.Surgery("SRG002", "PAT004", "Операция");
            billableList.Add(surgery2);

            var consultation = new Task_2_4_2.Consultation("CONS001", "DOC-cardio", "PAT005");
            billableList.Add(consultation);

            var icuBed = new Task_2_4_2.ICUBed(301);
            billableList.Add(icuBed);

            Console.WriteLine("Расчёт стоимости для всех сущностей:");
            foreach (var item in billableList)
            {
                Console.WriteLine($"  {item.GenerateInvoice()}");
            }
            Console.WriteLine();

            // Явная реализация интерфейсов
            Console.WriteLine("--- Явная реализация интерфейсов (EmergencyProcedure) ---");
            var emergency = new Task_2_4_2.EmergencyProcedure("EMRG001", "PAT006");

            Task_2_4_2.ISchedulable schedulable2 = emergency;
            Console.WriteLine("Вызов ISchedulable.Schedule() - немедленное назначение:");
            schedulable2.Schedule(DateTime.Now.AddHours(1), "ER-1");

            Task_2_4_2.IPrioritized prioritized = emergency;
            Console.WriteLine("Вызов IPrioritized.Schedule() - по приоритету:");
            prioritized.Schedule(1);
            Console.WriteLine();
        }

        private static void RunTask_2_4_3()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║  ЗАДАНИЕ 2.4.3: КОМБИНАЦИЯ АБСТРАКТНЫХ КЛАССОВ И     ║");
            Console.WriteLine("║                 ИНТЕРФЕЙСОВ (8 ИНТЕРФЕЙСОВ)           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            // Демонстрация абстрактных классов
            Console.WriteLine("--- Абстрактные классы в цепочке ---");
            Console.WriteLine("// new BaseEntity() - ОШИБКА: не можно инстанцировать абстрактный класс");
            Console.WriteLine("// new ClinicalEntity() - ОШИБКА: не можно инстанцировать абстрактный класс");
            Console.WriteLine("// new PersonEntity() - ОШИБКА: не можно инстанцировать абстрактный класс\n");

            // ===== Создание пациента (8 интерфейсов) =====
            Console.WriteLine("=== Patient с 8 интерфейсами ===");
            var patient = new Patient("Иван", "Петров", "ivan@example.com");

            Console.WriteLine($"ID пациента: {patient.Id}");
            Console.WriteLine($"Полное имя: {patient.GetFullName()}");
            Console.WriteLine($"Отделение: {patient.GetDepartment()}");
            Console.WriteLine($"Категория: {patient.GetClinicalCategory()}");
            Console.WriteLine($"Статус: {patient.ModifiedAt}");

            patient.RecordChange("DOCTOR-001", "Создание профиля");
            patient.AddProcedure("Консультация");
            patient.AddProcedure("УЗИ диагностика");

            Console.WriteLine($"Счёт: {patient.CalculateBill():C}");
            patient.Schedule(DateTime.Now.AddDays(1), "Cabinet-1");
            patient.SendNotification("Не забудьте о приёме завтра!");
            patient.StartMonitoring(patient.Id);
            var readings = patient.GetCurrentReadings();
            Console.WriteLine($"Показатели пульса: {readings["HeartRate"]}");

            Console.WriteLine("\n--- Сохранение пациента (SaveEntity Template Method) ---");
            patient.SaveEntity();
            Console.WriteLine();

            // ===== Демонстрация IMedicalEntity List =====
            Console.WriteLine("=== List<IMedicalEntity> с RecordChange() ===");
            var medicalEntities = new List<IMedicalEntity>();

            var patient2 = new Patient("Мария", "Иванова", "maria@example.com");
            medicalEntities.Add(patient2);

            var patientService = new PatientService("Петр", "Сидоров", "petr@example.com");
            medicalEntities.Add(patientService);

            var treatmentService = new TreatmentService("PAT-007", "DOC-001", "Физиотерапия");
            medicalEntities.Add(treatmentService);

            foreach (var entity in medicalEntities)
            {
                entity.RecordChange("ADMIN", "Запись в систему");
            }
            Console.WriteLine();

            // ===== Параллельная цепочка: PatientService =====
            Console.WriteLine("=== PatientService: Параллельная цепочка с RunService() ===");
            var service = new PatientService("Алексей", "Смирнов", "alex@example.com");
            service.RunService();
            Console.WriteLine();

            // ===== Параллельная цепочка: TreatmentService =====
            Console.WriteLine("=== TreatmentService: MedicalService<Treatment> ===");
            var treatService = new TreatmentService("PAT-008", "DOC-surgeon", "Хирургическая консультация");
            treatService.Schedule(DateTime.Now.AddDays(2), "OR-3");
            treatService.RunService();
            Console.WriteLine();

            Console.WriteLine("=== Завершение демонстрации Задания 2.4.3 ===");
        }
    }
}
