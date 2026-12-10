using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class Ward
    {
        private Dictionary<int, string> beds = new Dictionary<int, string>();

        public Ward()
        {
            for (int i = 1; i <= 10; i++)
            {
                beds[i] = null;
            }
        }

        public int CurrentOccupancy
        {
            get
            {
                int count = 0;
                foreach (var value in beds.Values)
                {
                    if (value != null)
                        count++;
                }
                return count;
            }
        }

        public int AvailableBeds
        {
            get { return beds.Count - CurrentOccupancy; }
        }

        public int AdmitPatient(string patientId)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("patientId is empty");

            foreach (var bed in beds.Keys)
            {
                if (beds[bed] == null)
                {
                    beds[bed] = patientId;
                    OnBedStatusChanged(bed, true);
                    return bed;
                }
            }
            return -1;
        }

        public bool DischargePatient(int bedNumber)
        {
            if (beds.ContainsKey(bedNumber) == false)
                return false;
            if (beds[bedNumber] == null)
                return false;

            beds[bedNumber] = null;
            OnBedStatusChanged(bedNumber, false);
            return true;
        }

        public bool TransferPatient(int fromBed, Ward targetWard)
        {
            if (targetWard == null)
                throw new ArgumentException("targetWard is null");
            if (beds.ContainsKey(fromBed) == false)
                return false;
            if (beds[fromBed] == null)
                return false;

            int newBed = targetWard.AdmitPatient(beds[fromBed]);
            if (newBed == -1)
                return false;

            beds[fromBed] = null;
            OnBedStatusChanged(fromBed, false);
            return true;
        }

        public string GetBedStatus(int bedNumber)
        {
            if (beds.ContainsKey(bedNumber) == false)
                return "Bed not found";
            if (beds[bedNumber] == null)
                return "Bed " + bedNumber + ": free";

            return "Bed " + bedNumber + ": " + beds[bedNumber];
        }

        private void OnBedStatusChanged(int bedNumber, bool isOccupied)
        {
            Console.WriteLine("[LOG] Bed " + bedNumber + ": " +
                              (isOccupied ? "occupied" : "free"));
        }
    // Лабораторная работа № 1
    }
}
