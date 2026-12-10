using System;

namespace HospitalSystem
{
    public class EmergencyPayment : PatientPayment
    {
        private decimal emergencyFee;
        private int triageLevel;

        public EmergencyPayment(decimal amount, string patientId, string paymentMethod,
                                decimal emergencyFee, int triageLevel)
            : base(amount, patientId, paymentMethod)
        {
            if (emergencyFee < 0)
                throw new ArgumentException("emergencyFee < 0");
            if (triageLevel < 1 || triageLevel > 5)
                throw new ArgumentException("triageLevel 1..5");

            this.emergencyFee = emergencyFee;
            this.triageLevel = triageLevel;
        }

        public override decimal CalculateAmount()
        {
            return base.CalculateAmount() + emergencyFee;
        }

        public override bool Process()
        {
            bool ok = base.Process();

            if (ok)
                Console.WriteLine("  [EmergencyPayment] Срочная обработка платежа, триаж " + triageLevel);

            return ok;
        }
    // Лабораторная работа № 2
    }
}
