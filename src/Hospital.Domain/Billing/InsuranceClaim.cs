using System;

namespace HospitalSystem
{
    public class InsuranceClaim : BillingTransaction
    {
        protected string insuranceProvider;
        protected string policyNumber;
        protected double coveragePercentage;

        public InsuranceClaim(decimal amount, string patientId,
                              string insuranceProvider, string policyNumber,
                              double coveragePercentage)
            : base(amount, patientId)
        {
            Console.WriteLine("  [ctor] InsuranceClaim");

            if (coveragePercentage < 0 || coveragePercentage > 100)
                throw new ArgumentException("coveragePercentage 0..100");

            this.insuranceProvider = insuranceProvider ?? "";
            this.policyNumber = policyNumber ?? "";
            this.coveragePercentage = coveragePercentage;
        }

        public string InsuranceProvider
        {
            get { return insuranceProvider; }
        }

        public string PolicyNumber
        {
            get { return policyNumber; }
        }

        public double CoveragePercentage
        {
            get { return coveragePercentage; }
        }

        public override bool Process()
        {
            if (!base.Validate())
                return false;

            Console.WriteLine("  [InsuranceClaim] Обработка страхового запроса у " + insuranceProvider);
            return base.Process();
        }

        public override decimal CalculateAmount()
        {
            decimal baseAmount = base.CalculateAmount();
            Console.WriteLine("  [InsuranceClaim] CalculateAmount: покрытие " + coveragePercentage + "%");
            return baseAmount * (decimal)coveragePercentage / 100m;
        }

        public override bool Validate()
        {
            return base.Validate()
                && !string.IsNullOrWhiteSpace(policyNumber)
                && !string.IsNullOrWhiteSpace(insuranceProvider);
        }
    // Лабораторная работа № 2
    }
}
