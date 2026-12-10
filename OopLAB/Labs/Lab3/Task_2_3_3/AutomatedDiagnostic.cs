using System;

namespace HospitalSystem
{
    public class AutomatedDiagnostic : DiagnosticProcedure
    {
        public override string Analyze()
        {
            return base.Analyze() + " + автоматизированный анализ";
        }

        public new string GenerateReport()
        {
            return "AutomatedDiagnostic: отчёт в автоматизированном формате";
        }
    }
}
