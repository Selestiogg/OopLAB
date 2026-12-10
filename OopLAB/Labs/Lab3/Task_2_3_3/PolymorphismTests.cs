using System;

namespace HospitalSystem
{
    public static class PolymorphismTests
    {
        public static void TestPolymorphism()
        {
            Console.WriteLine("----- Планы лечения: три переменные на один объект -----");

            IntensiveTreatment target = new IntensiveTreatment();
            TreatmentPlan plan1 = target;
            StandardTreatment plan2 = target;
            IntensiveTreatment plan3 = target;

            Console.WriteLine("TreatmentPlan | Execute()");
            plan1.Execute();
            Console.WriteLine("TreatmentPlan | Monitor()");
            plan1.Monitor();
            Console.WriteLine("StandardTreatment | Monitor()");
            plan2.Monitor();
            Console.WriteLine("IntensiveTreatment | Monitor()");
            plan3.Monitor();
            Console.WriteLine("IntensiveTreatment | Monitor(15)");
            plan3.Monitor(15);
            Console.WriteLine("TreatmentPlan | SaveToDatabase()");
            plan1.SaveToDatabase();
            Console.WriteLine("StandardTreatment | SaveToDatabase()");
            plan2.SaveToDatabase();
            Console.WriteLine("TreatmentPlan | Adjust()");
            plan1.Adjust();

            Console.WriteLine();
            Console.WriteLine("----- Диагностика: по одному объекту каждого типа -----");

            DiagnosticProcedure diagnostic = new DiagnosticProcedure();
            AutomatedDiagnostic automated = new AutomatedDiagnostic();
            AdvancedDiagnostic advanced = new AdvancedDiagnostic();
            AIEnhancedDiagnostic aiEnhanced = new AIEnhancedDiagnostic();

            Console.WriteLine(diagnostic.GenerateReport());
            Console.WriteLine(automated.GenerateReport());
            Console.WriteLine(advanced.GenerateReport());
            Console.WriteLine(aiEnhanced.GenerateReport());

            Console.WriteLine();
            Console.WriteLine("----- Диагностика: один объект AIEnhancedDiagnostic через четыре переменные -----");

            DiagnosticProcedure d1 = aiEnhanced;
            AutomatedDiagnostic d2 = aiEnhanced;
            AdvancedDiagnostic d3 = aiEnhanced;
            AIEnhancedDiagnostic d4 = aiEnhanced;

            Console.WriteLine("DiagnosticProcedure | GenerateReport() -> " + d1.GenerateReport());
            Console.WriteLine("AutomatedDiagnostic | GenerateReport() -> " + d2.GenerateReport());
            Console.WriteLine("AdvancedDiagnostic | GenerateReport() -> " + d3.GenerateReport());
            Console.WriteLine("AIEnhancedDiagnostic | GenerateReport() -> " + d4.GenerateReport());
            Console.WriteLine("DiagnosticProcedure | Analyze() -> " + d1.Analyze());

            Console.WriteLine();
            Console.WriteLine("----- Счета -----");

            InsuranceBillingReport insurance = new InsuranceBillingReport();
            BillingReport billing = insurance;

            Console.WriteLine("BillingReport | CalculateTotals() -> " + billing.CalculateTotals());
            Console.WriteLine("InsuranceBillingReport | CalculateTotals() -> " + insurance.CalculateTotals());
            Console.WriteLine("BillingReport | GenerateStatement() -> " + billing.GenerateStatement());
            Console.WriteLine("BillingReport | PrintReport()");
            billing.PrintReport();
            Console.WriteLine("InsuranceBillingReport | PrintReport()");
            insurance.PrintReport();

            Console.WriteLine();
            Console.WriteLine("Тип переменной          | Метод               | Вызванная версия");
            Console.WriteLine("TreatmentPlan           | Execute()           | IntensiveTreatment (override)");
            Console.WriteLine("TreatmentPlan           | Monitor()           | TreatmentPlan (new скрыл)");
            Console.WriteLine("StandardTreatment       | Monitor()           | StandardTreatment (new)");
            Console.WriteLine("DiagnosticProcedure     | GenerateReport()    | DiagnosticProcedure (new скрыл)");
            Console.WriteLine("AutomatedDiagnostic     | GenerateReport()    | AutomatedDiagnostic (new)");
            Console.WriteLine("AdvancedDiagnostic      | GenerateReport()    | AdvancedDiagnostic (new virtual)");
            Console.WriteLine("AIEnhancedDiagnostic    | GenerateReport()    | AIEnhancedDiagnostic (override)");
        }
    }
}
