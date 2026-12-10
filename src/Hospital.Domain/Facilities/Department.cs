using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class Department
    {
        public class TimeSlot
        {
            private DateTime startTime;
            private DateTime endTime;

            public TimeSlot(DateTime startTime, DateTime endTime)
            {
                if (endTime <= startTime)
                    throw new ArgumentException("endTime должен быть позже startTime");

                this.startTime = startTime;
                this.endTime = endTime;
            }

            public DateTime StartTime
            {
                get { return startTime; }
            }

            public DateTime EndTime
            {
                get { return endTime; }
            }

            public TimeSpan Duration
            {
                get { return endTime - startTime; }
            }
        // Лабораторная работа № 1
        }

        public class DepartmentSchedule
        {
            private TimeSlot[,] slots = new TimeSlot[7, 12];

            public bool BookSlot(int day, int slot, string activityCode)
            {
                if (day < 0 || day >= 7)
                    throw new ArgumentException("day 0..6");

                if (slot < 0 || slot >= 12)
                    throw new ArgumentException("slot 0..11");

                if (string.IsNullOrWhiteSpace(activityCode))
                    throw new ArgumentException("code is empty");

                if (slots[day, slot] != null)
                    return false;

                var start = DateTime.Today.AddDays(day).AddHours(9 + slot);
                slots[day, slot] = new TimeSlot(start, start.AddHours(1));
                return true;
            }

            public TimeSlot GetSlot(int day, int slot)
            {
                if (day < 0 || day >= 7)
                    throw new ArgumentException("day 0..6");
                if (slot < 0 || slot >= 12)
                    throw new ArgumentException("slot 0..11");

                return slots[day, slot];
            }

            public List<int> GetAvailableSlots(int day)
            {
                if (day < 0 || day >= 7)
                    throw new ArgumentException("day 0..6");

                var free = new List<int>();
                for (int s = 0; s < 12; s++)
                    if (slots[day, s] == null) free.Add(s);
                return free;
            }
        // Лабораторная работа № 1
        }

        private Dictionary<string, string> rooms = new Dictionary<string, string>();
        private List<string> staff = new List<string>();
        private List<string> equipment = new List<string>();

        public double OccupancyRate
        {
            get
            {
                if (rooms.Count == 0) return 0;
                int occupied = 0;
                foreach (var pair in rooms)
                    if (pair.Value != "Free") occupied++;
                return (double)occupied / rooms.Count;
            }
        }

        public static Department CreateSpecializedDepartment(string type)
        {
            Department dep = new Department();

            if (type == "cardio")
            {
                dep.AllocateRoom("101", "Кардиология");
                dep.AllocateRoom("102", "Склад");
            }
            else if (type == "neuro")
            {
                dep.AllocateRoom("201", "Неврология");
                dep.AllocateRoom("202", "Кабинет ЭЭГ");
            }
            else
            {
                throw new ArgumentException("unknown type");
            }

            return dep;
        }

        public void AllocateRoom(string roomNumber, string purpose)
        {
            if (string.IsNullOrWhiteSpace(roomNumber))
                throw new ArgumentException("roomNumber is empty");
            if (rooms.ContainsKey(roomNumber))
                throw new ArgumentException("room already exists");

            rooms[roomNumber] = purpose;
        }

        public void AssignStaff(string staffId)
        {
            if (string.IsNullOrWhiteSpace(staffId))
                throw new ArgumentException("staffId is empty");

            staff.Add(staffId);
        }

        public List<string> GetAvailableRooms()
        {
            List<string> free = new List<string>();
            foreach (var pair in rooms)
            {
                if (pair.Value == "Free")
                    free.Add(pair.Key);
            }
            return free;
        }

        public string GetRoomByNumber(string roomNumber)
        {
            if (rooms.ContainsKey(roomNumber) == false)
                return "Room not found";

            return "Room " + roomNumber + ": " + rooms[roomNumber];
        }

        public List<string> GetScheduleForDate(DateTime date)
        {
            return new List<string>();
        }
    // Лабораторная работа № 1
    }
}
