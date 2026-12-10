using System;

namespace HospitalSystem
{
    public class InsuranceBillingReport : BillingReport
    {
        public override string GenerateStatement()
        {
            return base.GenerateStatement() + " + страховые данные (полис, страховая компания)";
        }

        public new decimal CalculateTotals()
        {
            return base.CalculateTotals() * 0.2m;
        }

        public new void PrintReport()
        {
            Console.WriteLine("  [InsuranceBillingReport.PrintReport] " + GenerateStatement());
            Console.WriteLine("  [InsuranceBillingReport.PrintReport] Итого с учётом страховки: " + CalculateTotals());
            Console.WriteLine("  [InsuranceBillingReport.PrintReport] Копия отправлена страховой компании");
        }
    }
}
