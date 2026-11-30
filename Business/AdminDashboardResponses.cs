using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Business
{
   public class AdminDashboardResponses
    {
     public bool Success { get; set; }

     public string Message { get; set; }

     public int TotalFarmers { get; set; }

     public int TotalFarms { get; set; }

     public int TotalAIPredictions { get; set; }

     public int ActiveUsers { get; set; }

     public DataTable RecentUsers { get; set; } = new DataTable();
    }
}
