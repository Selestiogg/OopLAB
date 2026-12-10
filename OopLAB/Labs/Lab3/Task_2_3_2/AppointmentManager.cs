using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class AppointmentManager
    {
        private List<Appointment> appointments = new List<Appointment>();

        public Appointment Book(Patient patient, Doctor doctor, DateTime time)
        {
            return Book(patient, doctor, time, "Consultation");
        }

        public Appointment Book(Patient patient, Doctor doctor, Appointment.TimeSlot slot)
        {
            if (doctor == null)
                throw new ArgumentException("doctor is null");
            if (slot == null)
                throw new ArgumentException("slot is null");

            return CreateAppointment(patient, doctor.PersonId, slot.StartTime, slot.EndTime,
                                     Appointment.AppointmentType.Consultation);
        }

        public Appointment Book(Patient patient, string departmentName, DateTime time)
        {
            if (string.IsNullOrWhiteSpace(departmentName))
                throw new ArgumentException("departmentName is empty");

            return CreateAppointment(patient, "dept:" + departmentName, time,
                                     time.AddMinutes(Appointment.DEFAULT_DURATION_MINUTES),
                                     Appointment.AppointmentType.Consultation);
        }

        public List<Appointment> Book(List<Patient> patients, Doctor doctor,
                                      DateTime startTime, int intervalMinutes)
        {
            if (patients == null)
                throw new ArgumentException("patients is null");
            if (intervalMinutes <= 0)
                throw new ArgumentException("intervalMinutes must be > 0");

            List<Appointment> result = new List<Appointment>();
            DateTime current = startTime;

            foreach (Patient patient in patients)
            {
                result.Add(Book(patient, doctor, current));
                current = current.AddMinutes(intervalMinutes);
            }

            return result;
        }

        public Appointment Book(Patient patient, Doctor doctor, DateTime time, string appointmentType)
        {
            if (doctor == null)
                throw new ArgumentException("doctor is null");

            Appointment.AppointmentType type;
            if (!Enum.TryParse<Appointment.AppointmentType>(appointmentType, true, out type))
                type = Appointment.AppointmentType.Consultation;

            return CreateAppointment(patient, doctor.PersonId, time,
                                     time.AddMinutes(Appointment.DEFAULT_DURATION_MINUTES), type);
        }

        public bool Cancel(string appointmentId)
        {
            return Cancel(appointmentId, "Reason not specified");
        }

        public bool Cancel(string appointmentId, string reason)
        {
            Appointment appointment = Find(appointmentId);
            if (appointment == null)
                return false;
            if (!appointment.CanBeCancelled)
                return false;

            appointment.Cancel(reason);
            return true;
        }

        public bool Reschedule(string appointmentId, DateTime newTime)
        {
            Appointment appointment = Find(appointmentId);
            if (appointment == null)
                return false;
            if (!appointment.CanBeCancelled)
                return false;
            if (newTime <= DateTime.Now)
                return false;

            appointment.Reschedule(newTime);
            return true;
        }

        public bool Reschedule(string appointmentId, Appointment.TimeSlot newSlot)
        {
            if (newSlot == null)
                return false;

            return Reschedule(appointmentId, newSlot.StartTime);
        }

        public List<Appointment> GetAll()
        {
            return new List<Appointment>(appointments);
        }

        private Appointment Find(string appointmentId)
        {
            foreach (Appointment appointment in appointments)
            {
                if (appointment.AppointmentId == appointmentId)
                    return appointment;
            }

            return null;
        }

        private Appointment CreateAppointment(Patient patient, string doctorId, DateTime start,
                                              DateTime end, Appointment.AppointmentType type)
        {
            if (patient == null)
                throw new ArgumentException("patient is null");
            if (start <= DateTime.Now)
                throw new ArgumentException("time must be in the future");

            Appointment appointment = new Appointment(start, end, doctorId, type, patient.PersonId);
            appointments.Add(appointment);
            return appointment;
        }
    }
}
