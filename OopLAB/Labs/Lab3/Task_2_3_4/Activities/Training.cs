using System;

namespace HospitalSystem.Activities
{
    public class Training : AdministrativeActivity
    {
        private string trainingTopic;
        private string trainerName;

        public Training(string title, string departmentName, string organizer,
                        string trainingTopic, string trainerName)
            : base(title, departmentName, organizer)
        {
            this.trainingTopic = trainingTopic ?? "";
            this.trainerName = trainerName ?? "";
        }

        public override bool Execute()
        {
            bool ok = base.Execute();

            if (ok)
                Console.WriteLine("  [Training] Обучение по теме '" + trainingTopic + "', тренер: " + trainerName);

            return ok;
        }

        public override string GenerateReport()
        {
            return base.GenerateReport() +
                   " | Topic: " + trainingTopic +
                   " | Trainer: " + trainerName;
        }
    }
}
