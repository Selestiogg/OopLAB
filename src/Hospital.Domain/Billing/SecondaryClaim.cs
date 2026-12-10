using System;

namespace HospitalSystem
{
    public class SecondaryClaim : InsuranceClaim
    {
        private string primaryClaimId;
        private decimal remainingBalance;

        public SecondaryClaim(decimal amount, string patientId,
                              string insuranceProvider, string policyNumber,
                              double coveragePercentage,
                              string primaryClaimId, decimal remainingBalance)
            : base(amount, patientId, insuranceProvider, policyNumber, coveragePercentage)
        {
            if (remainingBalance < 0)
                throw new ArgumentException("remainingBalance < 0");

            this.primaryClaimId = primaryClaimId ?? "";
            this.remainingBalance = remainingBalance;
        }

        public override decimal CalculateAmount()
        {
            // вторичная страховка покрывает не больше остатка после первичной
            decimal covered = base.CalculateAmount();
            return covered < remainingBalance ? covered : remainingBalance;
        }

        public override bool Validate()
        {
            return base.Validate() && !string.IsNullOrWhiteSpace(primaryClaimId);
        }
    // Лабораторная работа № 2
    }
}
