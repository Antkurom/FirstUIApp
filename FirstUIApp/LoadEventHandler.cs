using System;
using System.Collections.Generic;
using System.Text;

namespace FirstUIApp
{
    // Responsible for populating UI lists when application data is loaded.
    // The handler reads the exchange rate list from the main form and converts
    // it into two separate string lists used to populate two ComboBox controls.
    // This keeps UI-loading behavior encapsulated and testable.
    internal class LoadEventHandler {
        private readonly MainForm _mainForm;
        public LoadEventHandler(MainForm mainForm) {
            _mainForm = mainForm;
        }
        // Called during form startup (Dispatcher.LoadAllCurrencies) to update
        // the From/To currency ComboBox data sources.
        public void Handle() {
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
        }
    } 
}