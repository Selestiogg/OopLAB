using System;

namespace HospitalSystem
{
    public class AIEnhancedDiagnostic : AdvancedDiagnostic
    {
        public override string Analyze()
        {
            return base.Analyze() + " + AI-рекомендации";
        }

        public override string GenerateReport()
        {
            return base.GenerateReport() + " + AI-интерпретация";
        }
    }
}
