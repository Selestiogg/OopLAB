using System;

namespace HospitalSystem
{
    public class Person
    {
        protected string personId;
        protected string firstName;
        protected string lastName;
        protected DateTime dateOfBirth;

        protected static int _counter = 1;

        public Person(string firstName, string lastName, DateTime dateOfBirth)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("firstName is empty");
            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("lastName is empty");

            this.personId = "P" + _counter++;
            this.firstName = firstName;
            this.lastName = lastName;
            this.dateOfBirth = dateOfBirth;
        }

        public string PersonId
        {
            get { return personId; }
        }

        public string FullName
        {
            get { return firstName + " " + lastName; }
        }

        public virtual string GetPersonInfo()
        {
            return firstName + " " + lastName +
                   " (ID: " + personId + ")";
        }

        public virtual string GetContactInfo()
        {
            return "Contact info not available";
        }
    // Лабораторная работа № 2
    }
}
