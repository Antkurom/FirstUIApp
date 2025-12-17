using System;
using System.Collections.Generic;
using System.Text;

namespace FirstUIApp
{
    internal class Aplication
    {
        private static Aplication _aplication = null!;
        private readonly MainForm _mainForm;
        public static Aplication Instance
        {
            get
            {
                if (_aplication == null)
                {
                    _aplication = new Aplication();
                }

                return _aplication;
            }
        }
        private Aplication()
        {
            _mainForm = MainForm.Instance;
        }

        public void setAllCurrencies()
        {
            List<string> currencies = new List<string>();
            List<ExchangeRate> rates = _mainForm.ExchangeRatesGridView;

            if (rates == null)
                return;

            foreach (var rate in rates)
            {
                currencies.Add(rate.CurrencyCode);
            }

            // Assign directly to the form's properties so the combo boxes update
            // Use copies so each ComboBox has its own list instance
            _mainForm.CurrencyComboBox1 = new List<string>(currencies);
            _mainForm.CurrencyComboBox2 = new List<string>(currencies);
            _mainForm.CurrencyComboBox3 = new List<string>(currencies);
            _mainForm.CurrencyComboBox4 = new List<string>(currencies);
            _mainForm.CurrencyComboBox5 = new List<string>(currencies);
        }

    }
}
