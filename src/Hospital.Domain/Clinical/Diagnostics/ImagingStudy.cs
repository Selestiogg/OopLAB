using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class ImagingStudy
    {
        public enum ImagingModality
        {
            XRay,
            CT,
            MRI,
            Ultrasound
        }

        public class DicomImage
        {
            private string imageId;
            private string filePath;
            private long sizeBytes;
            private DateTime capturedAt;

            public DicomImage(string imageId, string filePath,
                              long sizeBytes, DateTime capturedAt)
            {
                if (string.IsNullOrWhiteSpace(imageId))
                    throw new ArgumentException("imageId is empty");
                if (sizeBytes < 0)
                    throw new ArgumentException("sizeBytes < 0");

                this.imageId = imageId;
                this.filePath = filePath;
                this.sizeBytes = sizeBytes;
                this.capturedAt = capturedAt;
            }

            public string ImageId
            {
                get { return imageId; }
            }

            public string FilePath
            {
                get { return filePath; }
            }

            public long SizeBytes
            {
                get { return sizeBytes; }
            }

            public DateTime CapturedAt
            {
                get { return capturedAt; }
            }

            public double SizeMB
            {
                get { return sizeBytes / 1024.0 / 1024.0; }
            }
        // Лабораторная работа № 1
        }

        private List<DicomImage> images = new List<DicomImage>();
        private ImagingModality modality;
        private string findings;

        public ImagingStudy(ImagingModality modality)
        {
            this.modality = modality;
        }

        public ImagingModality Modality
        {
            get { return modality; }
        }

        public int ImageCount
        {
            get { return images.Count; }
        }

        public double TotalDataSizeMB
        {
            get
            {
                double total = 0;
                foreach (var i in images)
                    total = total + i.SizeMB;

                return total;
            }
        }

        public void AddImage(DicomImage image)
        {
            if (image == null)
                throw new ArgumentException("image is null");

            images.Add(image);
        }

        public void AddImage(string filePath, long sizeBytes)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("filePath is empty");

            string id = Guid.NewGuid().ToString();
            DicomImage img = new DicomImage(id, filePath, sizeBytes, DateTime.Now);
            images.Add(img);
        }

        public void AddFindings(string findings)
        {
            if (string.IsNullOrWhiteSpace(findings))
                throw new ArgumentException("findings is empty");

            this.findings = findings;
        }

        public string GenerateRadiologyReport()
        {
            return "Images: " + ImageCount +
                   ", Total: " + TotalDataSizeMB + " MB\n" +
                   "Findings: " + findings;
        }

        public DicomImage GetImageById(string imageId)
        {
            foreach (var i in images)
            {
                if (i.ImageId == imageId)
                    return i;
            }
            return null;
        }
    // Лабораторная работа № 1
    }
}
