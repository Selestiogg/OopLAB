using System;

namespace HospitalSystem
{
    public class IntensiveTreatment : StandardTreatment
    {
        public override bool Execute()
        {
            bool ok = base.Execute();
            Console.WriteLine("  [IntensiveTreatment] Интенсивные протоколы лечения");
            return ok;
        }

        public override void Adjust()
        {
            base.Adjust();
            Console.WriteLine("  [IntensiveTreatment] Корректировки интенсивной терапии");
        }

        public void Monitor(int intervalMinutes)
        {
            if (intervalMinutes <= 0)
                throw new ArgumentException("intervalMinutes must be > 0");

            Console.WriteLine("  [IntensiveTreatment] Мониторинг каждые " + intervalMinutes + " мин");
        }
    }
}
