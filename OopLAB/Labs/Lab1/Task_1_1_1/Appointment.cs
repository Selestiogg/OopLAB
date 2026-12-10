using System;

namespace HospitalSystem
{
    public class Appointment
    {
        public enum AppointmentStatus
        {
            Scheduled,
            Completed,
            Cancelled,
            CheckedIn
        }

        public enum AppointmentType
        {
            Consultation,
            Procedure,
            FollowUp,
            Emergency
        }

        public const int DEFAULT_DURATION_MINUTES = 30;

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
        }

        private static int _counter = 1;

        private string appointmentId;
        private string patientId = "";
        private TimeSlot slot;
        private AppointmentStatus status;
        private AppointmentType type;
        private string doctorId;

        public string AppointmentId
        {
            get { return appointmentId; }
        }

        public string PatientId
        {
            get { return patientId; }
        }

        public DateTime StartTime
        {
            get { return slot.StartTime; }
        }

        public AppointmentStatus Status
        {
            get { return status; }
        }

        public AppointmentType Type
        {
            get { return type; }
        }

        public string DoctorId
        {
            get { return doctorId; }
        }

        public bool IsUpcoming
        {
            get
            {
                if (slot == null) return false;
                if (slot.StartTime <= DateTime.Now) return false;
                return status == AppointmentStatus.Scheduled;
            }
        }

        public bool CanBeCancelled
        {
            get
            {
                if (status == AppointmentStatus.Completed) return false;
                if (status == AppointmentStatus.Cancelled) return false;
                return true;
            }
        }

        public Appointment(DateTime startTime, DateTime endTime,
                           string doctorId, AppointmentType type)
        {
            appointmentId = "A" + _counter++;
            slot = new TimeSlot(startTime, endTime);
            this.doctorId = doctorId;
            this.type = type;
            status = AppointmentStatus.Scheduled;
        }

        public Appointment(DateTime startTime, DateTime endTime,
                           string doctorId, AppointmentType type, string patientId)
            : this(startTime, endTime, doctorId, type)
        {
            this.patientId = patientId ?? "";
        }

        public void Schedule(DateTime dateTime, string doctorId)
        {
            AppointmentStatus old = status;

            slot = new TimeSlot(
                dateTime,
                dateTime.AddMinutes(DEFAULT_DURATION_MINUTES));
            this.doctorId = doctorId;
            status = AppointmentStatus.Scheduled;

            OnStatusChanged(old, status);
        }

        public void Reschedule(DateTime newDateTime)
        {
            AppointmentStatus old = status;

            slot = new TimeSlot(newDateTime, newDateTime.AddMinutes(DEFAULT_DURATION_MINUTES));

            OnStatusChanged(old, status);
        }

        public void Cancel(string reason)
        {
            AppointmentStatus old = status;
            status = AppointmentStatus.Cancelled;
            OnStatusChanged(old, status);

            Console.WriteLine("Причина отмены: " + reason);
        }

        public void CheckIn()
        {
            AppointmentStatus old = status;
            status = AppointmentStatus.CheckedIn;
            OnStatusChanged(old, status);
        }

        public override string ToString()
        {
            return "Appointment " + appointmentId + " [patient=" + patientId +
                   ", doctor=" + doctorId + ", start=" + slot.StartTime +
                   ", type=" + type + ", status=" + status + "]";
        }

        private void OnStatusChanged(AppointmentStatus oldStatus, AppointmentStatus newStatus)
        {
            Console.WriteLine("[LOG] Статус: " + oldStatus + " -> " + newStatus);
        }
    }
}
