using System;

namespace HospitalSystem
{
    public class DiagnosticProcedure
    {
        public virtual string Analyze()
        {
            return "DiagnosticProcedure: базовый анализ данных";
        }

        public virtual string GenerateReport()
        {
            return "DiagnosticProcedure: базовый отчёт о диагностике";
        }
    }
}
