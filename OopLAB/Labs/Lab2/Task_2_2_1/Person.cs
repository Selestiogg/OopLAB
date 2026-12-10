using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class Person
    {
        protected string personId;
        protected string firstName;
        protected string lastName;
        protected DateTime dateOfBirth;

        protected static int _counter = 1;

        public static bool TraceTasks = false;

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

        public virtual int GetAccessLevel()
        {
            return 0;
        }

        public virtual List<string> PerformDailyTasks()
        {
            List<string> tasks = new List<string> { "Check notifications" };
            TraceStep("Person", tasks);
            return tasks;
        }

        public virtual string GenerateReport()
        {
            return "Report: " + FullName + " (ID: " + personId + ")";
        }

        public string GetUniqueIdentifier()
        {
            return GetType().Name + "-" + personId;
        }

        protected static void TraceStep(string level, List<string> tasks)
        {
            if (TraceTasks)
                Console.WriteLine("  [" + level + "] задач в списке: " + tasks.Count +
                                  " -> " + string.Join(" | ", tasks));
        }
    }
}
