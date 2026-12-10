using System;
using System.Collections.Generic;
using HospitalSystem.Procedures;

namespace HospitalSystem
{
    public static class Lab2Demo
    {
        public static void Run()
        {
            Task221();
            Task222();
            Task223();
            Task224();
        }

        private static void Header(string text)
        {
            Console.WriteLine();
            Console.WriteLine("==================== " + text + " ====================");
        }

        // 2.2.1 Иерархия персонала
        private static void Task221()
        {
            Header("2.2.1 Иерархия персонала");

            Surgeon surgeon = new Surgeon("Иван", "Петров", new DateTime(1980, 4, 12),
                "LIC-100", "surgery", 15, 120);
            surgeon.AddCertifiedProcedure("Аппендэктомия");
            surgeon.AddPatient("patient1");

            Cardiologist cardiologist = new Cardiologist("Анна", "Смирнова", new DateTime(1984, 7, 3),
                "LIC-101", "cardio", 12);

            NursePractitioner nursePractitioner = new NursePractitioner(
                "Ольга", "Иванова", new DateTime(1990, 2, 20),
                "LIC-102", "nursing", 8, "Ward-3", "night", "REG-555", true);

            InPatient inPatient = new InPatient("Пётр", "Сидоров", new DateTime(1975, 9, 9),
                "INS-1", "205", DateTime.Now.AddDays(-3), DateTime.Now.AddDays(4));
            inPatient.AddToMedicalHistory("Операция 2023");

            EmergencyPatient emergencyPatient = new EmergencyPatient(
                "Мария", "Кузнецова", new DateTime(1995, 1, 15),
                "INS-2", 2, DateTime.Now, "боль в груди");

            AdministrativeStaff admin = new AdministrativeStaff(
                "Сергей", "Орлов", new DateTime(1988, 11, 30), "Cardio", "Director");

            Console.WriteLine("--- Person[] и GetPersonInfo() ---");
            Person[] people = new Person[]
            {
                surgeon, cardiologist, nursePractitioner,
                inPatient, emergencyPatient, admin
            };

            foreach (Person person in people)
            {
                Console.WriteLine(person.GetType().Name + ": " + person.GetPersonInfo());
            }

            Console.WriteLine();
            Console.WriteLine("--- Апкастинг: MedicalStaff хранит Surgeon ---");
            MedicalStaff staff = surgeon;
            Console.WriteLine("Тип в переменной: MedicalStaff, реальный тип: " + staff.GetType().Name);
            Console.WriteLine("Зарплата: " + staff.CalculateSalary());
            Console.WriteLine(staff.GetPersonInfo());

            Console.WriteLine();
            Console.WriteLine("--- Цепочка CalculateSalary() через 4 уровня ---");
            decimal salary = nursePractitioner.CalculateSalary();
            Console.WriteLine("Итоговая зарплата NursePractitioner: " + salary);

            Console.WriteLine();
            Console.WriteLine("--- Прочие методы ---");
            Console.WriteLine(cardiologist.PerformECG("patient1"));
            Console.WriteLine(cardiologist.ProvideConsultation("patient1", "аритмия"));
            Console.WriteLine("ScheduleSurgery: " +
                surgeon.ScheduleSurgery("patient1", "Аппендэктомия", DateTime.Now.AddDays(2)));
            Console.WriteLine("AssembleSurgicalTeam: " +
                surgeon.AssembleSurgicalTeam(new List<string> { "nurse1", "anesthetist1" }));
            Console.WriteLine("PrescribeMedication: " +
                nursePractitioner.PrescribeMedication("patient1", "Ибупрофен"));
            Console.WriteLine(nursePractitioner.CreateCarePlan("patient1"));
            Console.WriteLine("Счёт стационарного пациента: " + inPatient.CalculateBill());
            Console.WriteLine("Счёт экстренного пациента: " + emergencyPatient.CalculateBill());
            Console.WriteLine(emergencyPatient.GetTreatmentPlan());
            Console.WriteLine(admin.GetJobDescription());
        }

        // 2.2.2 Иерархия процедур
        private static void Task222()
        {
            Header("2.2.2 Иерархия процедур");

            Procedures.LabTest labTest = new Procedures.LabTest(
                "Общий анализ крови", "patient1", 500m, "Blood", "tech1");
            labTest.AddParameter("гемоглобин", 140);
            labTest.AddParameter("лейкоциты", 7.5);

            ImagingProcedure imaging = new ImagingProcedure(
                "МРТ головы", "patient1", 2000m, "Imaging", "MRI", "голова", "rad1");

            Surgery surgery = new Surgery(
                "Аппендэктомия", "patient1", 30000m, "Appendectomy", 60, "general");
            surgery.AssignDoctor("doc1");
            surgery.AssignTeam(new List<string> { "doc1", "nurse1", "anesthetist1" });

            PhysicalTherapy physio = new PhysicalTherapy(
                "ЛФК", "patient2", 1000m, 5, 45);
            physio.AssignDoctor("doc2");
            physio.AddExercise("Приседания");
            physio.AddExercise("Растяжка");

            RadiationTherapy radiation = new RadiationTherapy(
                "Лучевая терапия", "patient3", 3000m, 3, 30, 2.5, "грудная клетка");
            radiation.AssignDoctor("doc3");

            Vaccination vaccination = new Vaccination(
                "Вакцинация", "patient4", 800m, "18+", "раз в год",
                "Грипп-Вак", "BioPharm", 1);

            List<MedicalProcedure> procedures = new List<MedicalProcedure>
            {
                labTest, imaging, surgery, physio, radiation, vaccination
            };

            Console.WriteLine("--- Perform / CalculateCost / RequiresApproval через базовый тип ---");
            foreach (MedicalProcedure procedure in procedures)
            {
                Console.WriteLine();
                Console.WriteLine(">>> " + procedure.GetType().Name + " (" + procedure.ProcedureName + ")");
                bool ok = procedure.Perform();
                Console.WriteLine("Perform: " + ok);
                Console.WriteLine("CalculateCost: " + procedure.CalculateCost());
                Console.WriteLine("RequiresApproval: " + procedure.RequiresApproval());
            }

            Console.WriteLine();
            Console.WriteLine("--- Апкастинг: Treatment хранит Surgery ---");
            Treatment treatment = surgery;
            Console.WriteLine("Реальный тип: " + treatment.GetType().Name);
            Console.WriteLine("RequiresApproval: " + treatment.RequiresApproval());
            Console.WriteLine("CalculateCost: " + treatment.CalculateCost());

            Console.WriteLine();
            Console.WriteLine("--- Цепочка Perform() через 3 уровня (LabTest -> Diagnostic -> MedicalProcedure) ---");
            Procedures.LabTest chainTest = new Procedures.LabTest(
                "Анализ мочи", "patient5", 300m, "Urine", "tech2");
            chainTest.Perform();
        }

        // 2.2.3 Иерархия платежей
        private static void Task223()
        {
            Header("2.2.3 Иерархия платежей");

            Console.WriteLine("--- Цепочка конструкторов при создании PrimaryClaim ---");
            PrimaryClaim primary = new PrimaryClaim(
                10000m, "patient1", "Росгосстрах", "POL-1", 80, 500m);

            DirectPayment direct = new DirectPayment(2000m, "patient2", "card");
            SecondaryClaim secondary = new SecondaryClaim(
                5000m, "patient1", "Ингосстрах", "POL-2", 50, primary.TransactionId, 1500m);
            InstallmentPayment installment = new InstallmentPayment(
                9000m, "patient3", "cash", 3);
            EmergencyPayment emergency = new EmergencyPayment(
                4000m, "patient4", "card", 1000m, 2);
            Refund refund = new Refund(
                500m, "patient2", direct.TransactionId, "ошибочное списание");

            Console.WriteLine();
            Console.WriteLine("--- BillingTransaction[] ---");
            BillingTransaction[] transactions = new BillingTransaction[]
            {
                primary, secondary, direct, installment, emergency, refund
            };

            foreach (BillingTransaction transaction in transactions)
            {
                Console.WriteLine();
                Console.WriteLine(">>> " + transaction.GetType().Name + " " + transaction.TransactionId);
                Console.WriteLine("Process: " + transaction.Process());
                Console.WriteLine("Статус: " + transaction.Status);
                Console.WriteLine("CalculateAmount: " + transaction.CalculateAmount());
            }

            Console.WriteLine();
            Console.WriteLine("--- Апкастинг: InsuranceClaim хранит PrimaryClaim ---");
            InsuranceClaim claim = primary;
            Console.WriteLine("Реальный тип: " + claim.GetType().Name);
            Console.WriteLine("Покрытие: " + claim.CoveragePercentage + "%");

            Console.WriteLine();
            Console.WriteLine("--- Цепочка CalculateAmount() через 3 уровня ---");
            PrimaryClaim chainClaim = new PrimaryClaim(
                20000m, "patient9", "Росгосстрах", "POL-9", 90, 1000m);
            Console.WriteLine("Результат: " + chainClaim.CalculateAmount());

            Console.WriteLine();
            Console.WriteLine("--- Остальные методы ---");
            Console.WriteLine(direct.GenerateReceipt());
            Console.WriteLine("Осталось взносов: " + installment.GetRemainingInstallments());
            Console.WriteLine("Возврат части платежа: " + direct.ProcessRefund(300m));
        }

        // 2.2.4 Система управления больницей
        private static void Task224()
        {
            Header("2.2.4 Система управления больницей");

            HospitalManagementSystem hospital = new HospitalManagementSystem();

            Surgeon surgeon = new Surgeon("Иван", "Петров", new DateTime(1980, 4, 12),
                "LIC-200", "surgery", 15, 120);
            Cardiologist cardiologist = new Cardiologist("Анна", "Смирнова", new DateTime(1984, 7, 3),
                "LIC-201", "cardio", 12);
            NursePractitioner nursePractitioner = new NursePractitioner(
                "Ольга", "Иванова", new DateTime(1990, 2, 20),
                "LIC-202", "nursing", 8, "Ward-3", "day", "REG-777", true);
            Technician technician = new Technician("Дмитрий", "Волков", new DateTime(1992, 6, 1),
                "LIC-203", "lab", 5);
            AdministrativeStaff admin = new AdministrativeStaff(
                "Сергей", "Орлов", new DateTime(1988, 11, 30), "Cardio", "Manager");

            InPatient inPatient = new InPatient("Пётр", "Сидоров", new DateTime(1975, 9, 9),
                "INS-1", "205", DateTime.Now.AddDays(-2), DateTime.Now.AddDays(5));
            OutPatient outPatient = new OutPatient("Елена", "Мельникова", new DateTime(1982, 3, 14),
                "INS-2", DateTime.Now.AddDays(7), 2);
            EmergencyPatient emergencyPatient = new EmergencyPatient(
                "Мария", "Кузнецова", new DateTime(1995, 1, 15),
                "INS-3", 1, DateTime.Now, "потеря сознания");

            Console.WriteLine("--- Приём 8 человек через AdmitPatient (персонал и пациенты, всё как Person) ---");
            hospital.AdmitPatient(surgeon, "Хирургия");
            hospital.AdmitPatient(cardiologist, "Кардиология");
            hospital.AdmitPatient(nursePractitioner, "Хирургия");
            hospital.AdmitPatient(technician, "Лаборатория");
            hospital.AdmitPatient(admin, "Администрация");
            hospital.AdmitPatient(inPatient, "Хирургия");
            hospital.AdmitPatient(outPatient, "Кардиология");
            hospital.AdmitPatient(emergencyPatient, "Приёмное отделение");

            Console.WriteLine();
            Console.WriteLine("Всего людей в системе: " + hospital.PersonCount);
            Console.WriteLine("Пациентов: " + hospital.GetAllPatients().Count);
            Console.WriteLine("Медперсонала: " + hospital.GetAllMedicalStaff().Count);
            Console.WriteLine("Отчёт: " + hospital.GenerateReport(surgeon));

            Console.WriteLine();
            Console.WriteLine("--- Планирование процедур (через базовый тип MedicalProcedure) ---");

            Procedures.LabTest labTest = new Procedures.LabTest(
                "Анализ крови", inPatient.PersonId, 500m, "Blood", technician.PersonId);
            labTest.AddParameter("гемоглобин", 140);

            Surgery surgery = new Surgery(
                "Аппендэктомия", inPatient.PersonId, 30000m, "Appendectomy", 60, "general");

            PhysicalTherapy physio = new PhysicalTherapy(
                "ЛФК", outPatient.PersonId, 1000m, 5, 45);
            physio.AssignDoctor(cardiologist.PersonId);
            physio.AddExercise("Растяжка");

            Vaccination vaccination = new Vaccination(
                "Вакцинация", outPatient.PersonId, 800m, "18+", "раз в год",
                "Грипп-Вак", "BioPharm", 1);

            ImagingProcedure imaging = new ImagingProcedure(
                "КТ грудной клетки", emergencyPatient.PersonId, 2500m,
                "Imaging", "CT", "грудная клетка", "rad1");

            hospital.ScheduleProcedure(labTest, DateTime.Now.AddHours(2));
            hospital.ScheduleProcedure(surgery, DateTime.Now.AddDays(1));
            hospital.ScheduleProcedure(physio, DateTime.Now.AddDays(2));
            hospital.ScheduleProcedure(vaccination, DateTime.Now.AddDays(3));
            hospital.ScheduleProcedure(imaging, DateTime.Now.AddHours(5));

            Console.WriteLine();
            Console.WriteLine("--- Назначение персонала (определение реального типа) ---");
            Console.WriteLine("Хирург -> операция:");
            hospital.AssignStaffToProcedure(surgery, surgeon);
            Console.WriteLine("Кардиолог -> операция:");
            hospital.AssignStaffToProcedure(surgery, cardiologist);
            Console.WriteLine("Техник -> терапия:");
            hospital.AssignStaffToProcedure(physio, technician);
            Console.WriteLine("Кардиолог -> терапия:");
            hospital.AssignStaffToProcedure(physio, cardiologist);
            Console.WriteLine("Медсестра -> диагностика:");
            hospital.AssignStaffToProcedure(imaging, nursePractitioner);
            surgery.AddTeamMember(nursePractitioner.PersonId);

            Console.WriteLine();
            Console.WriteLine("--- Выполнение процедур ---");
            int done = hospital.PerformAllProcedures();
            Console.WriteLine("Выполнено процедур: " + done + " из " + hospital.ProcedureCount);

            Console.WriteLine();
            Console.WriteLine("--- Платежи (ProcessAllTransactions) ---");
            PrimaryClaim primary = new PrimaryClaim(
                10000m, inPatient.PersonId, "Росгосстрах", "POL-1", 80, 500m);
            DirectPayment direct = new DirectPayment(2000m, outPatient.PersonId, "card");
            InstallmentPayment installment = new InstallmentPayment(
                9000m, emergencyPatient.PersonId, "cash", 3);
            Refund refund = new Refund(
                500m, outPatient.PersonId, direct.TransactionId, "ошибочное списание");

            List<BillingTransaction> list = new List<BillingTransaction>
            {
                primary, direct, installment, refund
            };

            hospital.ProcessAllTransactions(list);
            Console.WriteLine("Транзакций в системе: " + hospital.TransactionCount);
        }
    // Лабораторная работа № 2
    }
}
