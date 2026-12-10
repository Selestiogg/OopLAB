using System;

namespace HospitalSystem
{
    public static class Lab1Demo
    {
        public static void Run()
        {
            Console.WriteLine("----- MedicalRecord -----");

            MedicalRecord record = new MedicalRecord(1, DateTime.Now);

            MedicalRecord.VitalSigns normal =
                new MedicalRecord.VitalSigns(36.6, 75, 110, 98);

            MedicalRecord.VitalSigns bad =
                new MedicalRecord.VitalSigns(39.0, 120, 130, 92);

            record.AddVitals(normal);
            record.AddVitals(bad);

            Console.WriteLine("HasCriticalValues: " + record.HasCriticalValues);
            Console.WriteLine("CheckForCriticalValues: " + record.CheckForCriticalValues());
            Console.WriteLine("CurrentVitals: " + record.CurrentVitals.Temperature);
            Console.WriteLine(record.GetRecordInfo());
            Console.WriteLine();

            Console.WriteLine("----- Prescription -----");

            Prescription presc = new Prescription("doc1", DateTime.Now);

            Prescription.Medicine med =
                new Prescription.Medicine("Аспирин", "Ацетилсалициловая", "таблетки");

            Prescription.Dosage dos =
                new Prescription.Dosage(1, "2 раза в день", 10);

            presc.AddMedication(med, dos);
            presc.AddMedication("Парацетамол", "3 раза в день");
            presc.AddMedication(med, 2, "утром");

            presc.CheckInteractions();

            Console.WriteLine("IsValid: " + presc.IsValid);
            Console.WriteLine("IsFilled до: " + presc.IsFilled);

            presc.MarkAsFilled();
            Console.WriteLine("IsFilled после: " + presc.IsFilled);
            Console.WriteLine();

            Console.WriteLine("----- Appointment -----");

            Appointment app = new Appointment(
                DateTime.Now.AddDays(1),
                DateTime.Now.AddDays(1).AddMinutes(30),
                "doc1",
                Appointment.AppointmentType.Consultation);

            Console.WriteLine("IsUpcoming: " + app.IsUpcoming);
            Console.WriteLine("CanBeCancelled: " + app.CanBeCancelled);

            app.CheckIn();
            Console.WriteLine("Status после CheckIn: " + app.Status);

            app.Cancel("пациент передумал");
            Console.WriteLine("Status после Cancel: " + app.Status);
            Console.WriteLine();

            Console.WriteLine("----- Department -----");

            Department dep = Department.CreateSpecializedDepartment("cardio");

            dep.AssignStaff("staff1");
            dep.AssignStaff("staff2");

            Console.WriteLine("OccupancyRate: " + dep.OccupancyRate);
            Console.WriteLine("Комната 101: " + dep.GetRoomByNumber("101"));
            Console.WriteLine("Комната 999: " + dep.GetRoomByNumber("999"));

            Department.DepartmentSchedule schedule = new Department.DepartmentSchedule();

            Console.WriteLine("BookSlot 1: " + schedule.BookSlot(0, 3, "cardio"));
            Console.WriteLine("BookSlot 2: " + schedule.BookSlot(0, 3, "eeg"));
            Console.WriteLine("Свободных слотов: " + schedule.GetAvailableSlots(0).Count);
            Console.WriteLine();

            Console.WriteLine("----- MedicalEquipment -----");

            MedicalEquipment eq = new MedicalEquipment(
                "eq1",
                MedicalEquipment.EquipmentType.Diagnostic,
                DateTime.Now.AddDays(-40));

            Console.WriteLine("NeedsMaintenanceCheck: " + eq.NeedsMaintenanceCheck);
            Console.WriteLine("Available: " + eq.CheckAvailability());

            eq.RecordUsage("проведено УЗИ");
            Console.WriteLine("Status: " + eq.Status);

            eq.ScheduleMaintenance(DateTime.Now.AddDays(1));
            Console.WriteLine("Status после обслуживания: " + eq.Status);
            Console.WriteLine();

            Console.WriteLine("----- Ward -----");

            Ward ward = new Ward();

            int bed1 = ward.AdmitPatient("patient1");
            int bed2 = ward.AdmitPatient("patient2");

            Console.WriteLine("Занято коек: " + ward.CurrentOccupancy);
            Console.WriteLine("Свободно: " + ward.AvailableBeds);
            Console.WriteLine("Койка 1: " + ward.GetBedStatus(bed1));

            ward.DischargePatient(bed1);
            Console.WriteLine("После выписки: " + ward.CurrentOccupancy);

            Ward ward2 = new Ward();
            ward2.AdmitPatient("patient3");
            ward.TransferPatient(bed2, ward2);
            Console.WriteLine("В ward2 после перевода: " + ward2.CurrentOccupancy);
            Console.WriteLine();

            Console.WriteLine("----- LabTest -----");

            LabTest lab = new LabTest(LabTest.TestCategory.Blood);

            lab.AddParameter("гемоглобин", 140, 120, 160, "г/л");
            lab.AddParameter("лейкоциты", "7.5", "10^9/л");
            lab.AddParameter("тромбоциты", 180, 150, 400, "10^9/л");

            Console.WriteLine("гемоглобин: " + lab.GetParameterByName("гемоглобин").Value);
            Console.WriteLine("HasAbnormalResults: " + lab.HasAbnormalResults);

            lab.ProcessSample();
            Console.WriteLine("Status: " + lab.Status);

            lab.CompleteTest();
            Console.WriteLine("IsCompleted: " + lab.IsCompleted);
            Console.WriteLine();

            Console.WriteLine("----- ImagingStudy -----");

            ImagingStudy study = new ImagingStudy(ImagingStudy.ImagingModality.MRI);

            study.AddImage("C:/img/1.dcm", 5 * 1024 * 1024);
            study.AddImage("C:/img/2.dcm", 3 * 1024 * 1024);
            study.AddFindings("Патологий не обнаружено");

            Console.WriteLine("Снимков: " + study.ImageCount);
            Console.WriteLine("Размер: " + study.TotalDataSizeMB + " MB");
            Console.WriteLine(study.GenerateRadiologyReport());
            Console.WriteLine();

            Console.WriteLine("----- DiagnosticReport -----");

            DiagnosticReport report = new DiagnosticReport();

            report.AddTest(lab);
            report.AddImagingStudy(study);

            Console.WriteLine("HasCriticalFindings: " + report.HasCriticalFindings);
            Console.WriteLine(report.GenerateReport("summary"));
            Console.WriteLine(report.GenerateReport());

            report.Submit();
            Console.WriteLine("Status после Submit: " + report.Status);

            report.Approve("chief");
            Console.WriteLine("Status после Approve: " + report.Status);
            Console.WriteLine();

            Console.WriteLine("----- Исключения -----");

            try
            {
                LabTest badLab = new LabTest(LabTest.TestCategory.Blood);
                badLab.AddParameter(null);
            }
            catch (InvalidTestParameterException ex)
            {
                Console.WriteLine("Поймали InvalidTestParameterException: " + ex.Message);
            }

            try
            {
                DiagnosticReport badReport = new DiagnosticReport();
                badReport.Approve("chief");
            }
            catch (ReportStatusException ex)
            {
                Console.WriteLine("Поймали ReportStatusException: " + ex.Message);
            }
        }
    // Лабораторная работа № 1
    }
}
