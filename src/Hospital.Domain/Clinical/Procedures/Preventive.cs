using System;

namespace HospitalSystem.Procedures
{
    public class Preventive : MedicalProcedure
    {
        protected string recommendedAge;
        protected string frequency;

        public Preventive(string procedureName, string patientId, decimal cost,
                          string recommendedAge, string frequency)
            : base(procedureName, patientId, cost)
        {
            this.recommendedAge = recommendedAge ?? "";
            this.frequency = frequency ?? "";
        }

        public override bool Perform()
        {
            Console.WriteLine("  [Preventive] Perform: вызываем base (MedicalProcedure)");
            bool ok = base.Perform();

            if (ok)
                Console.WriteLine("  [Preventive] Профилактическая документация оформлена (возраст: " +
                                  recommendedAge + ", периодичность: " + frequency + ")");

            return ok;
        }

        public override bool RequiresApproval()
        {
            return false;
        }
    // Лабораторная работа № 2
    }
}
