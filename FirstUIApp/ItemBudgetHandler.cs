using System;
using System.Collections.Generic;
using System.Text;

namespace FirstUIApp
{
    internal class ItemBudgetHandler
    {
        private static ItemBudgetHandler _itemBudgetHandler = null!;
        private readonly MainForm _mainForm;
        private readonly CurrencyTransferEventHandler _currencyHandler;
        public static ItemBudgetHandler Instance
        {
            get
            {
                if (_itemBudgetHandler == null)
                {
                    _itemBudgetHandler = new ItemBudgetHandler();
                }
                return _itemBudgetHandler;
            }
        }
        private ItemBudgetHandler()
        {
            _mainForm = MainForm.Instance;
            _currencyHandler = CurrencyTransferEventHandler.Instance;
        }
    }
    public class ItemBudget
    {
        public string ItemName { get; set; } = string.Empty;
        public decimal BudgetAmount { get; set; }
        public string BudgetCurrency { get; set; } = string.Empty;
        public decimal PriceAmount { get; set; }
        public string PriceCurrency { get; set; } = string.Empty;
        public decimal InvestmentAmount { get; set; }
        public string InvestmentCurrency { get; set; } = string.Empty;
    }
}
