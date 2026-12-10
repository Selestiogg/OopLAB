using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class BillingTransaction
    {
        protected string transactionId;
        protected decimal amount;
        protected DateTime transactionDate;
        protected string status;
        protected string patientId;

        protected static int _counter = 1;
        private static Dictionary<string, BillingTransaction> registry =
            new Dictionary<string, BillingTransaction>();

        public BillingTransaction(decimal amount, string patientId)
        {
            Console.WriteLine("  [ctor] BillingTransaction");

            this.transactionId = "T" + _counter++;
            this.amount = amount;
            this.patientId = patientId ?? "";
            this.transactionDate = DateTime.Now;
            this.status = "Pending";

            registry[transactionId] = this;
        }

        public string TransactionId
        {
            get { return transactionId; }
        }

        public string Status
        {
            get { return status; }
        }

        public string PatientId
        {
            get { return patientId; }
        }

        public static BillingTransaction FindById(string id)
        {
            if (id != null && registry.ContainsKey(id))
                return registry[id];

            return null;
        }

        public void MarkAsRefunded()
        {
            status = "Refunded";
        }

        public virtual bool Process()
        {
            if (!Validate())
            {
                Console.WriteLine("  Транзакция " + transactionId + " не прошла проверку");
                return false;
            }

            if (!ApplyBusinessRules())
                return false;

            status = "Completed";
            Console.WriteLine("  Транзакция " + transactionId + " выполнена, сумма: " + amount);
            return true;
        }

        public virtual decimal CalculateAmount()
        {
            Console.WriteLine("  [BillingTransaction] CalculateAmount: базовая сумма " + amount);
            return amount;
        }

        public virtual bool Validate()
        {
            return amount > 0 && !string.IsNullOrWhiteSpace(patientId);
        }

        protected virtual bool ApplyBusinessRules()
        {
            return true;
        }
    // Лабораторная работа № 2
    }
}
