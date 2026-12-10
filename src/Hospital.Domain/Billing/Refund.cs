using System;

namespace HospitalSystem
{
    public class Refund : BillingTransaction
    {
        private string originalTransactionId;
        private string refundReason;

        public Refund(decimal amount, string patientId,
                      string originalTransactionId, string refundReason)
            : base(amount, patientId)
        {
            this.originalTransactionId = originalTransactionId ?? "";
            this.refundReason = refundReason ?? "";
        }

        public string OriginalTransactionId
        {
            get { return originalTransactionId; }
        }

        public string RefundReason
        {
            get { return refundReason; }
        }

        public override bool Validate()
        {
            return base.Validate() && !string.IsNullOrWhiteSpace(originalTransactionId);
        }

        public override bool Process()
        {
            bool ok = base.Process();

            if (ok)
            {
                BillingTransaction original = BillingTransaction.FindById(originalTransactionId);
                if (original != null)
                {
                    original.MarkAsRefunded();
                    Console.WriteLine("  Исходная транзакция " + originalTransactionId + " помечена как возвращённая");
                }
            }

            return ok;
        }

        public override decimal CalculateAmount()
        {
            return -Math.Abs(base.CalculateAmount());
        }
    // Лабораторная работа № 2
    }
}
