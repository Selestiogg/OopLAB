using System;

namespace HospitalSystem.Procedures
{
    public class ImagingProcedure : Diagnostic
    {
        private string modality;
        private string bodyPart;
        private string radiologistId;

        public ImagingProcedure(string procedureName, string patientId, decimal cost,
                                string diagnosticType, string modality,
                                string bodyPart, string radiologistId)
            : base(procedureName, patientId, cost, diagnosticType)
        {
            this.modality = modality ?? "";
            this.bodyPart = bodyPart ?? "";
            this.radiologistId = radiologistId ?? "";
        }

        public override bool Perform()
        {
            Console.WriteLine("  [ImagingProcedure] Perform: вызываем base (Diagnostic)");
            bool ok = base.Perform();

            if (ok)
                Console.WriteLine("  [ImagingProcedure] Получены изображения (" + modality +
                                  "), область: " + bodyPart);

            return ok;
        }

        public override decimal CalculateCost()
        {
            decimal equipmentCost;
            switch (modality)
            {
                case "MRI": equipmentCost = 8000m; break;
                case "CT": equipmentCost = 6000m; break;
                case "XRay": equipmentCost = 1500m; break;
                default: equipmentCost = 3000m; break;
            }

            return base.CalculateCost() + equipmentCost;
        }

        public string GenerateImagingReport()
        {
            return "Imaging report: " + modality + ", область: " + bodyPart +
                   ", радиолог: " + radiologistId + ", результат: " + results;
        }
    // Лабораторная работа № 2
    }
}
