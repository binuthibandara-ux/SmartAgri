using System;
using System.Collections.Generic;
using System.Text;

namespace Business
{
    public class DiseaseRecord
    {
        public int DiseaseRecordID { get; set; }

        public int FieldCropID { get; set; }

        public string ImagePath { get; set; }

        public string DiseaseName { get; set; }

        public decimal ConfidenceScore { get; set; }

        public DateTime DetectedDate { get; set; }

        public string Recommendation { get; set; }
    }
}
