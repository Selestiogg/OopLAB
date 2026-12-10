using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_3
{
    // ===== УРОВЕНЬ 3: КЛИНИЧЕСКИЙ КЛАСС =====

    /// <summary>
    /// Абстрактный класс ClinicalEntity реализует IMedicalEntity + IValidatable + IPersistable
    /// Итого 4 интерфейса: IIdentifiable, IAuditable, IValidatable, IPersistable
    /// </summary>
    public abstract class ClinicalEntity : BaseEntity, IValidatable, IPersistable
    {
        protected List<string> _validationErrors;

        public ClinicalEntity()
        {
            _validationErrors = new List<string>();
        }

        // ===== Частичная реализация IValidatable =====

        // abstract override
        public override abstract bool Validate();

        public virtual List<string> GetValidationErrors()
        {
            _validationErrors.Clear();
            if (string.IsNullOrEmpty(_id))
                _validationErrors.Add("ID не может быть пустым");
            return new List<string>(_validationErrors);
        }

        // ===== Частичная реализация IPersistable =====

        public bool Save()
        {
            return SaveEntity();
        }

        public abstract bool Delete();

        public abstract void Load(string id);

        // ===== Новые абстрактные методы =====

        public abstract string GetDepartment();

        public abstract string GetClinicalCategory();
    }
}
