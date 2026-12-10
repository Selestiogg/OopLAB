using System;
using System.Collections.Generic;
using HospitalSystem.Procedures;

namespace HospitalSystem
{
    public class HospitalManagementSystem
    {
        private List<Person> allPersons = new List<Person>();
        private List<MedicalProcedure> procedures = new List<MedicalProcedure>();
        private List<BillingTransaction> transactions = new List<BillingTransaction>();

        public int PersonCount
        {
            get { return allPersons.Count; }
        }

        public int ProcedureCount
        {
            get { return procedures.Count; }
        }

        public int TransactionCount
        {
            get { return transactions.Count; }
        }

        public void AdmitPatient(Patient patient, string departmentName)
        {
            if (patient == null)
                throw new ArgumentException("patient is null");

            AdmitPatient((Person)patient, departmentName);
        }

        public void AdmitPatient(Person person, string departmentName)
        {
            if (person == null)
                throw new ArgumentException("person is null");
            if (string.IsNullOrWhiteSpace(departmentName))
                throw new ArgumentException("departmentName is empty");

            allPersons.Add(person);

            if (person is Patient)
                Console.WriteLine("Поступление пациента: " + person.GetPersonInfo() +
                                  " -> отделение " + departmentName);
            else if (person is MedicalStaff)
                Console.WriteLine("Принят сотрудник: " + person.GetPersonInfo() +
                                  " -> отделение " + departmentName);
            else
                Console.WriteLine("Принят: " + person.GetPersonInfo() +
                                  " -> отделение " + departmentName);
        }

        public void ScheduleProcedure(MedicalProcedure procedure, DateTime time)
        {
            if (procedure == null)
                throw new ArgumentException("procedure is null");

            procedure.ScheduledDate = time;
            procedures.Add(procedure);
            Console.WriteLine("Запланирована процедура " + procedure.ProcedureId +
                              " (" + procedure.ProcedureName + ") на " + time);
        }

        public bool ProcessBilling(BillingTransaction transaction)
        {
            if (transaction == null)
                throw new ArgumentException("transaction is null");

            transactions.Add(transaction);
            return transaction.Process();   // вызов через базовый тип
        }

        public string GenerateReport(Person person)
        {
            if (person == null)
                throw new ArgumentException("person is null");

            return person.GetPersonInfo();  // вызов через базовый тип
        }

        public void ProcessAllTransactions(List<BillingTransaction> trans)
        {
            if (trans == null)
                throw new ArgumentException("trans is null");

            decimal total = 0;

            foreach (BillingTransaction transaction in trans)
            {
                if (!transactions.Contains(transaction))
                    transactions.Add(transaction);

                Console.WriteLine("Транзакция " + transaction.TransactionId + " (" +
                                  transaction.GetType().Name + ")");

                bool valid = transaction.Validate();
                bool processed = valid && transaction.Process();

                if (transaction is InsuranceClaim claim)
                {
                    Console.WriteLine("  Страховой случай: " + claim.InsuranceProvider +
                                      ", полис " + claim.PolicyNumber +
                                      ", покрытие " + claim.CoveragePercentage + "%");
                }
                else if (transaction is PatientPayment payment)
                {
                    Console.WriteLine("  Платёж пациента: способ " + payment.PaymentMethod +
                                      ", подтверждение " + payment.ConfirmationNumber);
                }
                else if (transaction is Refund refund)
                {
                    Console.WriteLine("  Возврат по транзакции " + refund.OriginalTransactionId +
                                      ", причина: " + refund.RefundReason);
                }

                if (processed)
                    total += transaction.CalculateAmount();
                else
                    Console.WriteLine("  Транзакция не обработана");
            }

            Console.WriteLine("Итоговая сумма обработанных транзакций: " + total);
        }

        public bool AssignStaffToProcedure(MedicalProcedure procedure, MedicalStaff staff)
        {
            if (procedure == null)
                throw new ArgumentException("procedure is null");
            if (staff == null)
                throw new ArgumentException("staff is null");

            if (procedure is Surgery surgery)
            {
                if (staff is Surgeon)
                {
                    surgery.AddTeamMember(staff.PersonId);
                    if (!surgery.HasDoctor)
                        surgery.AssignDoctor(staff.PersonId);

                    Console.WriteLine("  Хирург " + staff.FullName + " добавлен в бригаду");
                    return true;
                }

                Console.WriteLine("  Для операции нужен хирург, а не " + staff.GetType().Name);
                return false;
            }
            else if (procedure is Therapy therapy)
            {
                if (staff is Technician || staff is Nurse)
                {
                    therapy.AssignTherapist(staff.PersonId);
                    Console.WriteLine("  " + staff.FullName + " назначен терапевтом");
                    return true;
                }

                Console.WriteLine("  Для терапии нужен техник или медсестра, а не " + staff.GetType().Name);
                return false;
            }
            else if (procedure is Diagnostic diagnostic)
            {
                diagnostic.AssignStaff(staff.PersonId);
                Console.WriteLine("  " + staff.FullName + " назначен на диагностику");
                return true;
            }

            Console.WriteLine("  Неизвестный тип процедуры: " + procedure.GetType().Name);
            return false;
        }

        public int PerformAllProcedures()
        {
            int done = 0;

            foreach (MedicalProcedure procedure in procedures)
            {
                Console.WriteLine("Выполнение " + procedure.ProcedureId + " (" +
                                  procedure.GetType().Name + ")");
                if (procedure.Perform())
                    done++;
            }

            return done;
        }

        public List<Patient> GetAllPatients()
        {
            List<Patient> result = new List<Patient>();

            foreach (Person person in allPersons)
            {
                if (person is Patient patient)
                    result.Add(patient);
            }

            return result;
        }

        public List<MedicalStaff> GetAllMedicalStaff()
        {
            List<MedicalStaff> result = new List<MedicalStaff>();

            foreach (Person person in allPersons)
            {
                if (person is MedicalStaff staff)
                    result.Add(staff);
            }

            return result;
        }
    // Лабораторная работа № 2
    }
}
