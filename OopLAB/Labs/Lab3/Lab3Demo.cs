using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public static class Lab3Demo
    {
        public static void Run()
        {
            Task231();
            Task233();
            Task232();
            Task234();
        }

        private static void Header(string text)
        {
            Console.WriteLine();
            Console.WriteLine("==================== " + text + " ====================");
        }

        private static string Describe(Procedures.MedicalProcedure procedure)
        {
            return procedure.ProcedureId + " | " + procedure.GetType().Name +
                   " | " + procedure.ProcedureName +
                   " | status=" + procedure.Status +
                   " | date=" + procedure.ScheduledDate;
        }

        private static void Task231()
        {
            Header("2.3.1 Виртуальные методы и переопределение");

            Surgeon surgeon = new Surgeon("Иван", "Петров", new DateTime(1980, 4, 12),
                "LIC-100", "surgery", 15, 120);
            surgeon.AddCertifiedProcedure("Appendectomy");
            surgeon.AssembleSurgicalTeam(new List<string> { "nurse1", "anesthetist1" });

            Physician physician = new Physician("Игорь", "Козлов", new DateTime(1979, 8, 2),
                "LIC-101", "therapy", 14);

            NursePractitioner nursePractitioner = new NursePractitioner(
                "Ольга", "Иванова", new DateTime(1990, 2, 20),
                "LIC-102", "nursing", 8, "Ward-3", "day", "REG-555", true);

            InPatient inPatient = new InPatient("Пётр", "Сидоров", new DateTime(1975, 9, 9),
                "INS-1", "205", DateTime.Now.AddDays(-3), DateTime.Now.AddDays(4));
            inPatient.AddToMedicalHistory("Appendicitis 2024");

            EmergencyPatient emergencyPatient = new EmergencyPatient(
                "Мария", "Кузнецова", new DateTime(1995, 1, 15),
                "INS-2", 2, DateTime.Now, "chest pain");

            AdministrativeStaff admin = new AdministrativeStaff(
                "Сергей", "Орлов", new DateTime(1988, 11, 30), "Cardio", "Manager");

            List<Person> people = new List<Person>
            {
                surgeon, physician, nursePractitioner,
                inPatient, emergencyPatient, admin
            };

            Console.WriteLine("--- Цикл по List<Person> ---");
            foreach (Person person in people)
            {
                Console.WriteLine(person.GetUniqueIdentifier());
                Console.WriteLine("Access level: " + person.GetAccessLevel());

                List<string> tasks = person.PerformDailyTasks();
                Console.WriteLine("Tasks (" + tasks.Count + "): " + string.Join("; ", tasks));

                Console.WriteLine(person.GenerateReport());
                Console.WriteLine();
            }

            Console.WriteLine("--- Цепочка PerformDailyTasks: Person -> MedicalStaff -> Doctor -> Surgeon ---");
            Person.TraceTasks = true;
            surgeon.PerformDailyTasks();
            Person.TraceTasks = false;

            Console.WriteLine();
            Console.WriteLine("--- Цепочка PerformDailyTasks: NursePractitioner ---");
            Person.TraceTasks = true;
            nursePractitioner.PerformDailyTasks();
            Person.TraceTasks = false;

            Console.WriteLine();
            Console.WriteLine("--- Цепочка ProcessPatient через три уровня (Surgeon -> Doctor -> MedicalStaff) ---");
            surgeon.ProcessPatient(inPatient);

            Console.WriteLine();
            Console.WriteLine("--- ProcessPatient у остальных ---");
            physician.ProcessPatient(emergencyPatient);
            nursePractitioner.ProcessPatient(inPatient);

            Console.WriteLine();
            Console.WriteLine("--- Хирургия и обходы ---");
            Console.WriteLine("PerformSurgery: " + surgeon.PerformSurgery(inPatient.PersonId, "Appendectomy"));
            foreach (string note in surgeon.ConductRounds())
                Console.WriteLine("  " + note);

            Console.WriteLine();
            Console.WriteLine("--- Оценка медсестры и запрос услуги ---");
            Nurse nurse = nursePractitioner;
            Console.WriteLine(nurse.ConductPatientAssessment(inPatient));
            Patient patientVariable = inPatient;
            Console.WriteLine("RequestService: " + patientVariable.RequestService("Meal request"));

            Console.WriteLine();
            Console.WriteLine("--- GetUniqueIdentifier и SubmitTimesheet не зависят от типа переменной ---");
            Person asPerson = surgeon;
            MedicalStaff asStaff = surgeon;
            Doctor asDoctor = surgeon;

            Console.WriteLine("Person -> " + asPerson.GetUniqueIdentifier());
            Console.WriteLine("Surgeon -> " + surgeon.GetUniqueIdentifier());
            Console.WriteLine("SubmitTimesheet через MedicalStaff:");
            asStaff.SubmitTimesheet();
            Console.WriteLine("SubmitTimesheet через Doctor:");
            asDoctor.SubmitTimesheet();
        }

        private static void Task233()
        {
            Header("2.3.3 Сокрытие методов");
            PolymorphismTests.TestPolymorphism();
        }

        private static void Task232()
        {
            Header("2.3.2 Перегрузка методов");

            ProcedureManager manager = new ProcedureManager();
            AdvancedProcedureManager advanced = new AdvancedProcedureManager();

            Doctor doctor = new Doctor("Анна", "Смирнова", new DateTime(1984, 7, 3),
                "LIC-201", "cardio", 12);
            Surgeon surgeon = new Surgeon("Иван", "Петров", new DateTime(1980, 4, 12),
                "LIC-202", "surgery", 15, 120);
            Patient patient = new Patient("Елена", "Мельникова", new DateTime(1982, 3, 14), "INS-5");

            Console.WriteLine("--- CreateProcedure: все пять перегрузок ---");
            Procedures.MedicalProcedure created1 = manager.CreateProcedure("Blood pressure check");
            Procedures.MedicalProcedure created2 = manager.CreateProcedure("Dressing", doctor);
            Procedures.MedicalProcedure created3 = manager.CreateProcedure("Injection", doctor, DateTime.Now.AddDays(1));
            Procedures.MedicalProcedure created4 = manager.CreateProcedure("lab", patient);
            Procedures.MedicalProcedure created5 = manager.CreateProcedure("surgery", patient, "Surgery department", DateTime.Now.AddDays(2));
            Console.WriteLine(Describe(created1));
            Console.WriteLine(Describe(created2));
            Console.WriteLine(Describe(created3));
            Console.WriteLine(Describe(created4));
            Console.WriteLine(Describe(created5));
            Console.WriteLine("Отделение процедуры " + created5.ProcedureId + ": " + manager.GetDepartment(created5.ProcedureId));

            Console.WriteLine();
            Console.WriteLine("--- Schedule: все пять перегрузок ---");
            Console.WriteLine("Schedule(patient, procedure): " + manager.Schedule(patient, created1));
            Console.WriteLine("Schedule(patient, procedure, time): " + manager.Schedule(patient, created2, DateTime.Now.AddDays(3)));
            List<Procedures.MedicalProcedure> batch = new List<Procedures.MedicalProcedure> { created3, created4, created5 };
            Console.WriteLine("Schedule(patient, list): " + manager.Schedule(patient, batch));
            Procedures.MedicalProcedure roomProcedure = manager.CreateProcedure("Ultrasound check");
            Console.WriteLine("Schedule(patient, procedure, doctor, room): " + manager.Schedule(patient, roomProcedure, doctor, "Room-12"));
            Console.WriteLine("Комната: " + manager.GetRoom(roomProcedure.ProcedureId));
            Console.WriteLine("Schedule(patientId, name, time): " + manager.Schedule(patient.PersonId, "ECG", DateTime.Now.AddDays(4)));
            Console.WriteLine("Всего назначено пациенту: " + manager.GetProcedures(patient).Count);

            Console.WriteLine();
            Console.WriteLine("--- Базовый ProcedureManager.Process ---");
            Procedures.Treatment dressing = new Procedures.Treatment("Dressing change", patient.PersonId, 200m);
            dressing.AssignDoctor(doctor.PersonId);
            Console.WriteLine("Process(procedure): " + manager.Process(dressing));

            Console.WriteLine();
            Console.WriteLine("--- AdvancedProcedureManager через переменную базового типа ---");
            ProcedureManager viaBase = advanced;

            Procedures.ImagingProcedure imaging = new Procedures.ImagingProcedure(
                "Chest X-ray", patient.PersonId, 1500m, "Imaging", "XRay", "chest", "rad1");
            advanced.MarkEquipmentUnavailable("imaging-unit");
            Console.WriteLine("Process(imaging), оборудование недоступно: " + viaBase.Process(imaging));
            advanced.MarkEquipmentAvailable("imaging-unit");
            Console.WriteLine("Process(imaging), оборудование доступно: " + viaBase.Process(imaging));

            Procedures.Treatment injection = new Procedures.Treatment("Vitamin injection", patient.PersonId, 150m);
            Console.WriteLine("Process(procedure, doctor): " + viaBase.Process(injection, doctor));

            Procedures.Surgery surgery = new Procedures.Surgery(
                "Appendectomy", patient.PersonId, 30000m, "Appendectomy", 60, "general");
            Console.WriteLine("Process(surgery, doctor), врач не хирург: " + viaBase.Process(surgery, doctor));

            Procedures.Treatment bandage = new Procedures.Treatment("Bandage", patient.PersonId, 100m);
            bandage.AssignDoctor(doctor.PersonId);
            Procedures.Treatment massage = new Procedures.Treatment("Massage", patient.PersonId, 300m);
            massage.AssignDoctor(doctor.PersonId);
            List<Procedures.MedicalProcedure> processBatch = new List<Procedures.MedicalProcedure> { bandage, massage };
            Console.WriteLine("Process(list) через ProcedureManager: " + viaBase.Process(processBatch));

            Console.WriteLine();
            Console.WriteLine("--- Новые перегрузки доступны только через AdvancedProcedureManager ---");
            Procedures.Treatment checkup = new Procedures.Treatment("Check-up", patient.PersonId, 250m);
            Console.WriteLine("Process(procedure, doctor, room): " + advanced.Process(checkup, doctor, "Room-5"));

            surgery.AssignDoctor(surgeon.PersonId);
            Console.WriteLine("Process(surgery, team): " + advanced.Process(surgery, new List<string> { surgeon.PersonId, "nurse1", "anesthetist1" }));

            Console.WriteLine();
            Console.WriteLine("--- AppointmentManager: все перегрузки Book ---");
            AppointmentManager appointments = new AppointmentManager();
            Patient patient2 = new Patient("Олег", "Новиков", new DateTime(1990, 5, 5), "INS-6");
            Patient patient3 = new Patient("Ирина", "Белова", new DateTime(1988, 6, 6), "INS-7");

            Appointment a1 = appointments.Book(patient, doctor, DateTime.Now.AddDays(1));
            Appointment a2 = appointments.Book(patient, doctor, new Appointment.TimeSlot(DateTime.Now.AddDays(2), DateTime.Now.AddDays(2).AddMinutes(45)));
            Appointment a3 = appointments.Book(patient2, "Cardiology", DateTime.Now.AddDays(3));
            List<Appointment> a4 = appointments.Book(new List<Patient> { patient, patient2, patient3 }, doctor, DateTime.Now.AddDays(4), 20);
            Appointment a5 = appointments.Book(patient3, doctor, DateTime.Now.AddDays(5), "FollowUp");

            Console.WriteLine(a1);
            Console.WriteLine(a2);
            Console.WriteLine(a3);
            foreach (Appointment appointment in a4)
                Console.WriteLine(appointment);
            Console.WriteLine(a5);

            Console.WriteLine();
            Console.WriteLine("--- Cancel и Reschedule ---");
            Console.WriteLine("Cancel(id): " + appointments.Cancel(a1.AppointmentId));
            Console.WriteLine("Cancel(id, reason): " + appointments.Cancel(a2.AppointmentId, "patient request"));
            Console.WriteLine("Reschedule(id, time): " + appointments.Reschedule(a3.AppointmentId, DateTime.Now.AddDays(6)));
            Console.WriteLine("Reschedule(id, slot): " + appointments.Reschedule(a5.AppointmentId, new Appointment.TimeSlot(DateTime.Now.AddDays(7), DateTime.Now.AddDays(7).AddMinutes(30))));
            Console.WriteLine("Cancel несуществующей: " + appointments.Cancel("A999"));

            Console.WriteLine();
            Console.WriteLine("--- MedicationManager ---");
            MedicationManager medications = new MedicationManager();
            Prescription.Medicine aspirin = new Prescription.Medicine("Aspirin", "Acetylsalicylic acid", "tablet");
            Prescription.Medicine warfarin = new Prescription.Medicine("Warfarin", "Warfarin sodium", "tablet");
            Prescription.Medicine paracetamol = new Prescription.Medicine("Paracetamol", "Paracetamol", "tablet");

            Prescription p1 = medications.Prescribe(patient, aspirin);
            Prescription p2 = medications.Prescribe(patient, paracetamol, new Prescription.Dosage(2, "three times a day", 5));
            Prescription p3 = medications.Prescribe(patient2, new List<Prescription.Medicine> { aspirin, paracetamol }, 10);
            Prescription p4 = medications.Prescribe(p3, warfarin);
            Prescription p5 = medications.Prescribe(patient3, "Ibuprofen", 1.5, "twice a day");
            Console.WriteLine(p1);
            Console.WriteLine(p2);
            Console.WriteLine(p3);
            Console.WriteLine(p4);
            Console.WriteLine(p5);

            Console.WriteLine("CheckInteractions(patient, warfarin): " + medications.CheckInteractions(patient, warfarin));
            List<string> conflicts = medications.CheckInteractions(patient2, new List<Prescription.Medicine> { warfarin });
            Console.WriteLine("CheckInteractions(patient2, list): " + (conflicts.Count == 0 ? "нет конфликтов" : string.Join("; ", conflicts)));
            Console.WriteLine("CheckInteractions(prescription): " + medications.CheckInteractions(p4));
            Console.WriteLine("Активных рецептов у пациента: " + medications.GetActivePrescriptions(patient).Count);
        }

        private static void Task234()
        {
            Header("2.3.4 Комплексная полиморфная система");

            Activities.Surgery surgery1 = new Activities.Surgery("Appendectomy", "patient1", "doc1", "Appendectomy", 60);
            surgery1.AddTeamMember("nurse1");
            surgery1.AddTeamMember("anesthetist1");

            Activities.Surgery surgery2 = new Activities.Surgery("Knee surgery", "patient2", "doc2", "Orthopedic");
            surgery2.AddTeamMember("nurse2");
            surgery2.AddTeamMember("anesthetist2");

            Activities.Consultation consultation = new Activities.Consultation(
                "Cardiology consultation", "patient3", "doc3", "Cardiology", "REF-1");
            Activities.Emergency emergency = new Activities.Emergency(
                "Emergency admission", "patient4", "doc4", 2, "chest pain");
            Activities.ClinicalActivity checkup = new Activities.ClinicalActivity(
                "Routine check-up", "patient5", "doc5");

            Activities.StaffMeeting meeting1 = new Activities.StaffMeeting("Morning briefing", "Surgery", "Head nurse");
            meeting1.AddAgendaItem("Schedule review");
            meeting1.AddAgendaItem("Equipment status");
            Activities.StaffMeeting meeting2 = new Activities.StaffMeeting("Quarterly meeting", "Administration", "Director");
            meeting2.AddAgendaItem("Budget");

            Activities.Training training = new Activities.Training(
                "CPR training", "Education", "HR", "CPR", "Dr. Smirnov");
            Activities.MaintenanceActivity maintenance = new Activities.MaintenanceActivity(
                "MRI maintenance", "Technical", "Engineer", "eq-mri", "Calibration");
            Activities.AdministrativeActivity audit = new Activities.AdministrativeActivity(
                "Records audit", "Administration", "Auditor");
            Activities.HospitalActivity generic = new Activities.HospitalActivity("Generic activity");

            List<Activities.HospitalActivity> activities = new List<Activities.HospitalActivity>
            {
                surgery1, surgery2, consultation, emergency, checkup,
                meeting1, meeting2, training, maintenance, audit, generic
            };

            Console.WriteLine("--- Цикл по List<HospitalActivity>: Schedule, Execute, GenerateReport, LogActivity ---");
            for (int i = 0; i < activities.Count; i++)
            {
                Activities.HospitalActivity activity = activities[i];
                string location = activity is Activities.Surgery ? "OR-1" : "Room-" + (100 + i);

                bool scheduled = activity.Schedule(DateTime.Now.AddHours(i + 1), location);
                bool executed = activity.Execute();

                Console.WriteLine(activity.GetType().Name + ": scheduled=" + scheduled + ", executed=" + executed);
                Console.WriteLine(activity.GenerateReport());
                activity.LogActivity();
                Console.WriteLine();
            }

            Console.WriteLine("--- Приоритеты и длительность (виртуальные методы) ---");
            foreach (Activities.HospitalActivity activity in activities)
                Console.WriteLine(activity.GetType().Name + ": priority=" + activity.GetPriority() +
                                  ", duration=" + activity.GetEstimatedDurationMinutes() + " min");

            Console.WriteLine();
            Console.WriteLine("--- Недоступный врач и занятое оборудование ---");
            Activities.ClinicalActivity.MarkDoctorUnavailable("docBusy");
            Activities.ClinicalActivity busy = new Activities.ClinicalActivity("Busy doctor visit", "patient8", "docBusy");
            Console.WriteLine("Schedule при недоступном враче: " + busy.Schedule(DateTime.Now.AddHours(2), "Room-1"));

            Activities.MaintenanceActivity.MarkEquipmentInUse("eq-ct");
            Activities.MaintenanceActivity ctMaintenance = new Activities.MaintenanceActivity(
                "CT maintenance", "Technical", "Engineer", "eq-ct", "Cleaning");
            Console.WriteLine("Schedule при занятом оборудовании: " + ctMaintenance.Schedule(DateTime.Now.AddHours(2), "Room-2"));

            Console.WriteLine();
            Console.WriteLine("--- Уведомления: override против new ---");
            Person recipient = new Patient("Анна", "Тестова", new DateTime(1993, 3, 3), "INS-9");

            Notification ref1 = new PushNotification("+31600000000", "token-123", "ALERT");
            SMSNotification ref2 = new PushNotification("+31600000000", "token-123", "ALERT");
            PushNotification ref3 = new PushNotification("+31600000000", "token-123", "ALERT");

            Console.WriteLine("Notification | FormatMessage -> " + ref1.FormatMessage("test"));
            Console.WriteLine("SMSNotification | FormatMessage -> " + ref2.FormatMessage("test"));
            Console.WriteLine("PushNotification | FormatMessage -> " + ref3.FormatMessage("test"));

            Console.WriteLine("Send через Notification:");
            ref1.Send(recipient);
            Console.WriteLine("Send через SMSNotification:");
            ref2.Send(recipient);

            Console.WriteLine();
            Console.WriteLine("--- Email, SMS, длинное сообщение ---");
            Notification email = new EmailNotification("hospital@clinic.org", "Appointment reminder");
            email.Send(recipient);
            Console.WriteLine("Email FormatMessage: " + email.FormatMessage("hello"));

            SMSNotification sms = new SMSNotification("+31611111111");
            string longText = new string('x', 200);
            Console.WriteLine("Длина SMS-сообщения после обрезки: " + sms.FormatMessage(longText).Length);
            Console.WriteLine("Notification.Send(person, message): " + email.Send(recipient, "Custom text"));
            Console.WriteLine("Каналы: " + email.GetChannelName() + ", " + sms.GetChannelName() + ", " + ref3.GetChannelName());
            Console.WriteLine("Send с null-получателем: " + sms.Send(null));

            Console.WriteLine();
            Console.WriteLine("--- ActivityManager ---");
            Activities.ActivityManager activityManager = new Activities.ActivityManager();

            Activities.Surgery managedSurgery = new Activities.Surgery("Hernia repair", "patient10", "docA", "Hernia");
            managedSurgery.AddTeamMember("nurseA");
            managedSurgery.AddTeamMember("anesthetistA");
            Activities.Consultation managedConsultation = new Activities.Consultation(
                "Neurology consultation", "patient11", "docB", "Neurology", "REF-2");
            Activities.StaffMeeting managedMeeting = new Activities.StaffMeeting("Shift handover", "Nursing", "Head nurse");
            managedMeeting.AddAgendaItem("Patient transfers");

            List<Activities.HospitalActivity> batch = new List<Activities.HospitalActivity>
            {
                managedSurgery, managedConsultation, managedMeeting
            };

            Console.WriteLine("ProcessActivities(List):");
            activityManager.ProcessActivities(batch);

            Activities.HospitalActivity[] array = new Activities.HospitalActivity[]
            {
                new Activities.Training("Fire safety", "Education", "HR", "Fire safety", "Instructor Brown"),
                new Activities.Emergency("Trauma case", "patient12", "docC", 1, "trauma")
            };

            Console.WriteLine();
            Console.WriteLine("ProcessActivities(array):");
            activityManager.ProcessActivities(array);

            Console.WriteLine();
            Console.WriteLine(activityManager.GenerateSchedule());

            Console.WriteLine("--- LogActivity и Emergency.Execute одинаковы при любой переменной ---");
            Activities.Emergency e1 = new Activities.Emergency("ER case 1", "p1", "docE1", 3, "fall");
            Activities.Emergency e2 = new Activities.Emergency("ER case 2", "p2", "docE2", 3, "fall");
            Activities.Emergency e3 = new Activities.Emergency("ER case 3", "p3", "docE3", 3, "fall");

            Activities.HospitalActivity v1 = e1;
            Activities.ClinicalActivity v2 = e2;
            Activities.Emergency v3 = e3;

            v1.Schedule(DateTime.Now.AddHours(1), "ER-1");
            v2.Schedule(DateTime.Now.AddHours(1), "ER-2");
            v3.Schedule(DateTime.Now.AddHours(1), "ER-3");

            Console.WriteLine("Execute через HospitalActivity: " + v1.Execute());
            Console.WriteLine("Execute через ClinicalActivity: " + v2.Execute());
            Console.WriteLine("Execute через Emergency: " + v3.Execute());

            v1.LogActivity();
            v2.LogActivity();
            v3.LogActivity();

            Console.WriteLine();
            Console.WriteLine("--- Генераторы отчётов ---");
            ReportGenerator generator = new ReportGenerator();
            DetailedReportGenerator detailed = new DetailedReportGenerator();
            ReportGenerator viaBase = detailed;

            Surgeon reportSurgeon = new Surgeon("Дмитрий", "Волков", new DateTime(1981, 1, 1),
                "LIC-900", "surgery", 10, 50);
            Patient reportPatient = new Patient("Елена", "Мельникова", new DateTime(1982, 3, 14), "INS-5");
            reportPatient.AddToMedicalHistory("Flu 2025");

            Console.WriteLine("ReportGenerator.Generate(patient):");
            Console.WriteLine(generator.Generate(reportPatient));
            Console.WriteLine("ReportGenerator (переменная) -> DetailedReportGenerator:");
            Console.WriteLine(viaBase.Generate(reportPatient));
            Console.WriteLine(viaBase.Generate(reportSurgeon));
            Console.WriteLine(viaBase.Generate("Cardiology"));
            Console.WriteLine("Generate(patient, includeBilling):");
            Console.WriteLine(detailed.Generate(reportPatient, true));
            Console.WriteLine("Generate(doctor, period):");
            Console.WriteLine(detailed.Generate(reportSurgeon, "Q1 2026"));

            List<string> patientReports = viaBase.Generate(new List<Patient> { reportPatient });
            Console.WriteLine("Generate(List<Patient>), элементов: " + patientReports.Count);
            List<string> doctorReports = viaBase.Generate(new List<Doctor> { reportSurgeon });
            Console.WriteLine("Generate(List<Doctor>), элементов: " + doctorReports.Count);
            Console.WriteLine(viaBase.GetReportTitle() + " / " + viaBase.FormatFooter());
        }
    }
}
