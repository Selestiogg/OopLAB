using System;

namespace HospitalSystem
{
    public class StandardTreatment : TreatmentPlan
    {
        public override bool Execute()
        {
            bool ok = base.Execute();
            Console.WriteLine("  [StandardTreatment] Стандартные протоколы лечения");
            return ok;
        }

        public new void Monitor()
        {
            Console.WriteLine("  [StandardTreatment] Мониторинг по стандартным показателям: пульс, давление, температура");
        }

        public override void Adjust()
        {
            base.Adjust();
            Console.WriteLine("  [StandardTreatment] Стандартные корректировки дозировок");
        }

        public new void SaveToDatabase()
        {
            Console.WriteLine("  [StandardTreatment] План сохранён: /storage/plans/standard.dat");
            Console.WriteLine("  [StandardTreatment] Лечащий врач уведомлён");
        }
    }
}
