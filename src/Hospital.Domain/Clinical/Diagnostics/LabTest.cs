using System;
using System.Collections.Generic;
using System.Globalization;

namespace HospitalSystem
{
    public class LabTest
    {
        public enum TestStatus
        {
            Pending,
            InProgress,
            Completed,
            Cancelled
        }

        public enum TestCategory
        {
            Blood,
            Urine,
            Tissue,
            Genetic
        }

        public class TestParameter
        {
            private string name;
            private double value;
            private double normalRangeMin;
            private double normalRangeMax;
            private string unit;

            public TestParameter(string name, double value,
                                 double normalRangeMin,
                                 double normalRangeMax,
                                 string unit)
            {
                if (string.IsNullOrWhiteSpace(name))
                    throw new ArgumentException("name is empty");
                if (normalRangeMin > normalRangeMax)
                    throw new ArgumentException("normalRangeMin > normalRangeMax");

                this.name = name;
                this.value = value;
                this.normalRangeMin = normalRangeMin;
                this.normalRangeMax = normalRangeMax;
                this.unit = unit;
            }

            public string Name
            {
                get { return name; }
            }

            public double Value
            {
                get { return value; }
            }

            public double NormalRangeMin
            {
                get { return normalRangeMin; }
            }

            public double NormalRangeMax
            {
                get { return normalRangeMax; }
            }

            public string Unit
            {
                get { return unit; }
            }

            public bool IsNormal
            {
                get
                {
                    return value >= normalRangeMin && value <= normalRangeMax;
                }
            }
        // Лабораторная работа № 1
        }

        private Dictionary<string, TestParameter> parameters = new Dictionary<string, TestParameter>();
        private TestStatus status;
        private TestCategory category;

        public LabTest(TestCategory category)
        {
            this.category = category;
            this.status = TestStatus.Pending;
        }

        public TestStatus Status
        {
            get { return status; }
        }

        public TestCategory Category
        {
            get { return category; }
        }

        public bool IsCompleted
        {
            get { return status == TestStatus.Completed; }
        }

        public bool HasAbnormalResults
        {
            get
            {
                foreach (var p in parameters.Values)
                {
                    if (p.IsNormal == false)
                        return true;
                }
                return false;
            }
        }

        public void AddParameter(TestParameter parameter)
        {
            if (parameter == null)
                throw new InvalidTestParameterException("parameter is null");
            if (parameters.ContainsKey(parameter.Name))
                throw new InvalidTestParameterException("parameter already exists");

            parameters.Add(parameter.Name, parameter);
        }

        public void AddParameter(string name, double value, string unit)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidTestParameterException("name is empty");

            TestParameter p = new TestParameter(name, value,
                double.MinValue, double.MaxValue, unit);

            parameters[name] = p;
        }

        public void AddParameter(string name, double value,
                                 double rangeMin, double rangeMax, string unit)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidTestParameterException("name is empty");
            if (rangeMin > rangeMax)
                throw new InvalidTestParameterException("rangeMin > rangeMax");

            TestParameter p = new TestParameter(name, value, rangeMin, rangeMax, unit);
            parameters[name] = p;
        }

        public void AddParameter(string name, string rawValue, string unit)
        {
            double parsed;
            if (double.TryParse(rawValue, NumberStyles.Any,
                                CultureInfo.InvariantCulture, out parsed) == false)
                throw new InvalidTestParameterException("cannot parse: " + rawValue);

            AddParameter(name, parsed, unit);
        }

        public void ProcessSample()
        {
            status = TestStatus.InProgress;
        }

        public void CompleteTest()
        {
            status = TestStatus.Completed;
            OnTestCompleted();

            foreach (var p in parameters.Values)
            {
                if (p.IsNormal == false)
                    OnAbnormalResultDetected(p.Name);
            }
        }

        public TestParameter GetParameterByName(string name)
        {
            if (parameters.ContainsKey(name))
                return parameters[name];

            return null;
        }

        public override string ToString()
        {
            return "LabTest [Category=" + category +
                   ", Status=" + status +
                   ", ParametersCount=" + parameters.Count + "]";
        }

        private void OnTestCompleted()
        {
            Console.WriteLine("Test completed");
        }

        private void OnAbnormalResultDetected(string parameterName)
        {
            Console.WriteLine("WARNING: abnormal result - " + parameterName);
        }
    // Лабораторная работа № 1
    }
}
