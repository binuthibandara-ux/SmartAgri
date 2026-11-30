using System;
using System.Collections.Generic;
using System.Text;

namespace Business
{
    public class OfficerDiseaseReport
    {
        public int DiseaseRecordID { get; set; }
        public string FarmerName { get; set; } = "";
        public string CropName { get; set; } = "";
        public string DiseaseName { get; set; } = "";
        public string ReportedDate { get; set; } = "";
        public string CaseStatus { get; set; } = "";
    }
}
