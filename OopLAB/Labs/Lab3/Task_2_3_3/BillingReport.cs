using System;

namespace HospitalSystem
{
    public class BillingReport
    {
        public virtual string GenerateStatement()
        {
            return "BillingReport: базовый счёт";
        }

        public virtual decimal CalculateTotals()
        {
            return 1000m;
        }

        public void PrintReport()
        {
            Console.WriteLine("  [BillingReport.PrintReport] " + GenerateStatement());
            Console.WriteLine("  [BillingReport.PrintReport] Итого: " + CalculateTotals());
        }
    }
}
