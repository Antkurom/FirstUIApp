using System;
using System.Collections.Generic;
using System.Text;

namespace FirstUIApp
{
    internal class InterestCalculateHandler
    {
        private readonly MainForm _mainForm;
        public InterestCalculateHandler(MainForm mainForm)
        {
            _mainForm = mainForm;
        }
    }
    public class InterestCalculateItem
    {
        public decimal PrincipalAmount { get; set; }
        public decimal RateOfInterest { get; set; }
        public int TimePeriodInYears { get; set; }
        public decimal SimpleInterest { get; set; }
        public decimal CompoundInterest { get; set; }
    }
}
