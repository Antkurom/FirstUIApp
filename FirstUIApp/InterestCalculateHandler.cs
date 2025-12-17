using System;
using System.Collections.Generic;
using System.Text;

namespace FirstUIApp
{
    internal class InterestCalculateHandler
    {
        private static InterestCalculateHandler _interestCalculateHandler = null!;
        private readonly MainForm _mainForm;
        public static InterestCalculateHandler Instance
        {
            get
            {
                if (_interestCalculateHandler == null)
                {
                    _interestCalculateHandler = new InterestCalculateHandler();
                }

                return _interestCalculateHandler;
            }
        }
        private InterestCalculateHandler()
        {
            _mainForm = MainForm.Instance;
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
