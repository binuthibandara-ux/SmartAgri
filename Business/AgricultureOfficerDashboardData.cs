using System;
using System.Collections.Generic;
using System.Text;

namespace Business
{
    public class AgricultureOfficerDashboardData
    {
        public bool Success { get; set; }

        public string Message { get; set; } = "";

        public int AssignedFarmers { get; set; }

        public int FarmersMonitored { get; set; }

        public int DiseaseReports { get; set; }

        public int PendingCases { get; set; }

        public List<OfficerDiseaseReport> RecentReports { get; set; }
            = new List<OfficerDiseaseReport>();
    }
}
