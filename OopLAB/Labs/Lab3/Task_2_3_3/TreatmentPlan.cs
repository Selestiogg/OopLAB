using System;

namespace HospitalSystem
{
    public class TreatmentPlan
    {
        public virtual bool Execute()
        {
            Console.WriteLine("  [TreatmentPlan] Выполнение базового плана лечения");
            return true;
        }

        public virtual void Monitor()
        {
            Console.WriteLine("  [TreatmentPlan] Базовый мониторинг состояния пациента");
        }

        public virtual void Adjust()
        {
            Console.WriteLine("  [TreatmentPlan] Корректировка базового плана лечения");
        }

        public void SaveToDatabase()
        {
            Console.WriteLine("  [TreatmentPlan] План сохранён: /storage/plans/base.dat");
        }
    }
}
