using System;

namespace HospitalSystem
{
    public class DirectPayment : PatientPayment
    {
        private string receiptNumber = "";

        public DirectPayment(decimal amount, string patientId, string paymentMethod)
            : base(amount, patientId, paymentMethod)
        {
        }

        public override bool Process()
        {
            if (!AuthorizePayment())
                return false;

            bool ok = base.Process();

            if (ok)
                receiptNumber = "RCP-" + transactionId;

            return ok;
        }

        public string GenerateReceipt()
        {
            if (receiptNumber == "")
                return "Чек не сформирован: платёж не проведён";

            return "Чек " + receiptNumber + ": " + amount + " (" + paymentMethod + ")";
        }
    // Лабораторная работа № 2
    }
}
