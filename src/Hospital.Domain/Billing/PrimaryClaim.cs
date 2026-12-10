using System;

namespace HospitalSystem
{
    public class PrimaryClaim : InsuranceClaim
    {
        private decimal deductibleAmount;

        public PrimaryClaim(decimal amount, string patientId,
                            string insuranceProvider, string policyNumber,
                            double coveragePercentage, decimal deductibleAmount)
            : base(amount, patientId, insuranceProvider, policyNumber, coveragePercentage)
        {
            Console.WriteLine("  [ctor] PrimaryClaim");

            if (deductibleAmount < 0)
                throw new ArgumentException("deductibleAmount < 0");

            this.deductibleAmount = deductibleAmount;
        }

        public override decimal CalculateAmount()
        {
            // PrimaryClaim -> InsuranceClaim -> BillingTransaction
            Console.WriteLine("  [PrimaryClaim] CalculateAmount: вызываем base (InsuranceClaim)");
            decimal covered = base.CalculateAmount();

            Console.WriteLine("  [PrimaryClaim] вычитаем франшизу " + deductibleAmount);
            decimal result = covered - deductibleAmount;
            return result < 0 ? 0 : result;
        }

        public override bool Process()
        {
            bool ok = base.Process();

            if (ok)
                Console.WriteLine("  [PrimaryClaim] Первичное страховое требование принято");

            return ok;
        }
    // Лабораторная работа № 2
    }
}
