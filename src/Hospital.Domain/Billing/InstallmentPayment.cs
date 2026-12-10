using System;

namespace HospitalSystem
{
    public class InstallmentPayment : PatientPayment
    {
        private int installmentCount;
        private decimal installmentAmount;
        private int currentInstallment;

        public InstallmentPayment(decimal amount, string patientId, string paymentMethod,
                                  int installmentCount)
            : base(amount, patientId, paymentMethod)
        {
            if (installmentCount <= 0)
                throw new ArgumentException("installmentCount must be > 0");

            this.installmentCount = installmentCount;
            this.installmentAmount = amount / installmentCount;
            this.currentInstallment = 0;
        }

        public override decimal CalculateAmount()
        {
            installmentAmount = base.CalculateAmount() / installmentCount;
            return installmentAmount;
        }

        public override bool Process()
        {
            bool ok = base.Process();

            if (ok)
            {
                currentInstallment++;
                Console.WriteLine("  Внесён платёж " + currentInstallment + " из " + installmentCount);
            }

            return ok;
        }

        public int GetRemainingInstallments()
        {
            return installmentCount - currentInstallment;
        }
    // Лабораторная работа № 2
    }
}
