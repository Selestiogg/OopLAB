using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_1
{
    /// <summary>
    /// Абстрактный класс для клинических наблюдений
    /// </summary>
    public abstract class ClinicalObservation : ClinicalRecord
    {
        protected List<string> _observations;

        public ClinicalObservation(string patientId) : base(patientId)
        {
            _observations = new List<string>();
        }

        /// <summary>
        /// Абстрактный метод записи наблюдения
        /// </summary>
        public abstract bool RecordObservation(string observation);

        /// <summary>
        /// Абстрактный метод получения наблюдений
        /// </summary>
        public abstract List<string> GetObservations();

        /// <summary>
        /// Переопределение GetSummary с добавлением информации о наблюдениях
        /// </summary>
        public override string GetSummary()
        {
            string baseSummary = base.GetSummary();
            return $"{baseSummary}, наблюдений: {_observations.Count}";
        }
    }
}
