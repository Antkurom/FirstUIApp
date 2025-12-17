class LoadEventHandler {
    private readonly  _mainForm;
    public LoadEventHandler(MainForm  mainForm) {
        _mainForm = mainForm;
    }

    void Handle() {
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