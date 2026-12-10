using System;

namespace HospitalSystem
{
    public class AdvancedDiagnostic : AutomatedDiagnostic
    {
        public override string Analyze()
        {
            return base.Analyze() + " + продвинутый анализ с машинным обучением";
        }

        public new virtual string GenerateReport()
        {
            return "AdvancedDiagnostic: отчёт продвинутой диагностики";
        }
    }
}
