using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_3
{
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
    }

    public class Treatment
    {
        public string TreatmentId { get; set; }
        public string PatientId { get; set; }
        public string TreatmentType { get; set; }
        public DateTime ScheduledDate { get; set; }

        public Treatment(string patientId, string treatmentType)
        {
            TreatmentId = $"TRT-{Guid.NewGuid().ToString().Substring(0, 8)}";
            PatientId = patientId;
            TreatmentType = treatmentType;
            ScheduledDate = DateTime.Now.AddDays(1);
        }
    }
}
