using System;
using System.Collections.Generic;
using System.Text;

namespace Business
{
   public class IrrigationHistoryItem
    {
        public DateTime AdviceDate { get; set; }
        public string WaterDecision { get; set; }
        public double? SuggestedWaterAmount { get; set; }
        public string Explanation { get; set; }
    }
}
