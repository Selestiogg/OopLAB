using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_1
{
    /// <summary>
    /// Абстрактный класс для клинических документов
    /// </summary>
    public abstract class ClinicalDocument : MedicalEntity
    {
        // Защищённые поля
        protected string _status;
        protected List<string> _signatures;

        public ClinicalDocument()
        {
            _status = "Active";
            _signatures = new List<string>();
        }

        /// <summary>
        /// Абстрактный метод подписания документа
        /// </summary>
        public abstract bool Sign(string doctorId);

        /// <summary>
        /// Абстрактный метод получения подписей
        /// </summary>
        public abstract List<string> GetSignatures();

        /// <summary>
        /// Защищённый абстрактный метод расчёта сроков действия
        /// </summary>
        protected abstract DateTime CalculateValidity();

        /// <summary>
        /// Виртуальный метод архивирования
        /// </summary>
        public virtual void Archive()
        {
            _status = "Archived";
            Console.WriteLine($"Документ {EntityType} архивирован");
        }

        public string GetStatus() => _status;
    }
}
