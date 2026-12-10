using System;

namespace HospitalSystem
{
    public class PatientPayment : BillingTransaction
    {
        protected string paymentMethod;
        protected string confirmationNumber = "";

        public PatientPayment(decimal amount, string patientId, string paymentMethod)
            : base(amount, patientId)
        {
            this.paymentMethod = paymentMethod ?? "";
        }

        public string PaymentMethod
        {
            get { return paymentMethod; }
        }

        public string ConfirmationNumber
        {
            get { return confirmationNumber; }
        }

        public override bool Process()
        {
            if (!base.Validate())
                return false;

            confirmationNumber = "CONF-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
            return base.Process();
        }

        public bool AuthorizePayment()
        {
            if (string.IsNullOrWhiteSpace(paymentMethod))
            {
                Console.WriteLine("  Способ оплаты не указан");
                return false;
            }

            Console.WriteLine("  Оплата авторизована, способ: " + paymentMethod);
            return true;
        }

        public bool ProcessRefund(decimal refundAmount)
        {
            if (status != "Completed")
                return false;
            if (refundAmount <= 0 || refundAmount > amount)
                return false;

            amount = amount - refundAmount;
            Console.WriteLine("  Возвращено " + refundAmount + ", остаток платежа " + amount);
            return true;
        }
    // Лабораторная работа № 2
    }
}
