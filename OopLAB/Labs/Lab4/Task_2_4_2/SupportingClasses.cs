using System;

namespace OopLAB.Labs.Lab4.Task_2_4_2
{
    /// <summary>
    /// Класс для хранения информации о временном слоте
    /// </summary>
    public class TimeSlot
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string LocationId { get; set; }

        public TimeSlot(DateTime startTime, DateTime endTime, string locationId)
        {
            StartTime = startTime;
            EndTime = endTime;
            LocationId = locationId;
        }

        public override string ToString()
        {
            return $"Слот: {StartTime:g} - {EndTime:g} в локации {LocationId}";
        }
    }

    /// <summary>
    /// Класс для рецепта
    /// </summary>
    public class Prescription
    {
        public string PrescriptionId { get; set; }
        public string PatientId { get; set; }
        public string Medication { get; set; }
        public DateTime DateIssued { get; set; }
        public DateTime DateExpires { get; set; }

        public Prescription(string patientId, string medication)
        {
            PrescriptionId = $"RX-{Guid.NewGuid().ToString().Substring(0, 8)}";
            PatientId = patientId;
            Medication = medication;
            DateIssued = DateTime.Now;
            DateExpires = DateTime.Now.AddDays(30);
        }

        public bool IsValid()
        {
            return DateTime.Now <= DateExpires;
        }

        public override string ToString()
        {
            return $"Рецепт {PrescriptionId}: {Medication} для пациента {PatientId}";
        }
    }
}
