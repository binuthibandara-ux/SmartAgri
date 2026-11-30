using System;
using System.Collections.Generic;
using System.Text;

namespace Business
{
    public class AIActivity
    {
        public int ActivityID { get; set; }
        public int UserID { get; set; }

        public string FarmerName { get; set; }
        public string Email { get; set; }

        public string FarmName { get; set; }
        public string FieldName { get; set; }
        public string CropName { get; set; }

        public string ActivityType { get; set; }
        public string PredictionResult { get; set; }

        public decimal? Confidence { get; set; }

        public DateTime ActivityDate { get; set; }

        public string ImagePath { get; set; }
        public string Recommendation { get; set; }
        public string CaseStatus { get; set; }

        public decimal? PredictedYield { get; set; }
        public string YieldUnit { get; set; }
        public string ModelVersion { get; set; }

        public string InputDetails { get; set; }
    }
}

