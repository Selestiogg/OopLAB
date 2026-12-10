using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class MedicalRecord
    {
        public class VitalSigns
        {
            private double temperature;
            private double heartRate;
            private double bloodPressure;
            private double oxygenSaturation;

            public VitalSigns(double temperature, double heartRate,
                              double bloodPressure, double oxygenSaturation)
            {
                if (temperature < 30 || temperature > 45)
                    throw new ArgumentException("Температура вне 30–45");
                if (heartRate < 20 || heartRate > 250)
                    throw new ArgumentException("Пульс вне 20–250");
                if (bloodPressure < 50 || bloodPressure > 250)
                    throw new ArgumentException("Давление вне 50–250");
                if (oxygenSaturation < 50 || oxygenSaturation > 100)
                    throw new ArgumentException("Сатурация вне 50–100");

                this.temperature = temperature;
                this.heartRate = heartRate;
                this.bloodPressure = bloodPressure;
                this.oxygenSaturation = oxygenSaturation;
            }

            public double Temperature
            {
                get { return temperature; }
            }

            public double HeartRate
            {
                get { return heartRate; }
            }

            public double BloodPressure
            {
                get { return bloodPressure; }
            }

            public double OxygenSaturation
            {
                get { return oxygenSaturation; }
            }

            public bool IsNormal =>
                temperature >= 36 && temperature <= 37.5 &&
                heartRate >= 60 && heartRate <= 100 &&
                bloodPressure >= 90 && bloodPressure <= 120 &&
                oxygenSaturation >= 95;
        // Лабораторная работа № 1
        }

        private static int _counter = 1;

        private int recordId;
        private int patientId;
        private DateTime dateCreated;
        private List<VitalSigns> vitalsHistory;
        private List<string> diagnoses;

        public int RecordId
        {
            get { return recordId; }
        }

        public int PatientId
        {
            get { return patientId; }
        }

        public DateTime DateCreated
        {
            get { return dateCreated; }
        }

        public MedicalRecord(int patientId, DateTime dateCreated,
                             List<VitalSigns> initialVitals)
        {
            recordId = _counter;
            _counter = _counter + 1;

            this.patientId = patientId;
            this.dateCreated = dateCreated;

            vitalsHistory = new List<VitalSigns>();
            if (initialVitals != null)
            {
                for (int i = 0; i < initialVitals.Count; i++)
                {
                    vitalsHistory.Add(initialVitals[i]);
                }
            }

            diagnoses = new List<string>();
        }

        public MedicalRecord(int patientId, DateTime dateCreated)
            : this(patientId, dateCreated, null)
        {
        }

        public MedicalRecord(int patientId)
            : this(patientId, DateTime.Now, null)
        {
        }

        public VitalSigns CurrentVitals
        {
            get
            {
                if (vitalsHistory.Count == 0)
                    return null;
                return vitalsHistory[vitalsHistory.Count - 1];
            }
        }

        public bool HasCriticalValues
        {
            get
            {
                for (int i = 0; i < vitalsHistory.Count; i++)
                {
                    if (vitalsHistory[i].IsNormal == false)
                        return true;
                }
                return false;
            }
        }

        public void AddVitals(VitalSigns vitals)
        {
            vitalsHistory.Add(vitals);

            if (vitals.IsNormal == false)
                OnCriticalValueDetected();
        }

        public void AddDiagnosis(string diagnosis)
        {
            diagnoses.Add(diagnosis);
        }

        public bool CheckForCriticalValues()
        {
            return HasCriticalValues;
        }

        public string GetRecordInfo()
        {
            return "MedicalRecord [RecordId=" + recordId +
                   ", PatientId=" + patientId +
                   ", DateCreated=" + dateCreated +
                   ", VitalsHistoryCount=" + vitalsHistory.Count +
                   ", DiagnosesCount=" + diagnoses.Count + "]";
        }

        public override string ToString()
        {
            return GetRecordInfo();
        }

        private void OnCriticalValueDetected()
        {
            Console.WriteLine("Critical values detected in medical record " + recordId);
        }
    // Лабораторная работа № 1
    }
}
