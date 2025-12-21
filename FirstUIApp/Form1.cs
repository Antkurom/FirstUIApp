using System.ComponentModel;
namespace FirstUIApp
{
    // MainForm is the primary Windows Form for the application. It exposes a set
    // of properties that act as a thin adapter between the UI controls (ComboBox,
    // DataGridView, NumericUpDown, Labels etc.) and the rest of the application.
    // 
    // Important notes for maintainers:
    // - Several properties intentionally expose control values (e.g. `InitialAmount`,
    //   `InterestRate`) so handler classes can read/write them without direct
    //   coupling to control instances.
    // - Properties that expose lists (e.g. `ExchangeRatesGridView`,
    //   `InterestCalculateViewGridView`) are bound to the corresponding
    //   `DataGridView.DataSource` and must remain compatible with the types used
    //   by the handlers.
    // - The constructor configures a couple of UI defaults (auto-generated
    //   columns for the interest results and a default interest type selection)
    //   so calculations behave consistently when the user first opens the form.
    public partial class MainForm : Form
    {
        // Fields from form used in the first UI tab(Currency Transfer)
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<ExchangeRate> ExchangeRatesGridView
        {
            get => (List<ExchangeRate>)dataGridView1.DataSource;
            set => dataGridView1.DataSource = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<string> CurrencyComboBox1
        {
            get => (List<string>)cmbFromCurrency.DataSource;
            set => cmbFromCurrency.DataSource = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<string> CurrencyComboBox2
        {
            get => (List<string>)cmbToCurrency.DataSource;
            set => cmbToCurrency.DataSource = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FromCurrencyCode
        {
            get => cmbFromCurrency.Text;
            set => cmbFromCurrency.Text = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ToCurrencyCode
        {
            get => cmbToCurrency.Text;
            set => cmbToCurrency.Text = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal AmountToConvert
        {
            get => Convert.ToDecimal(txtConvertAmount.Text);
            set => txtConvertAmount.Text = Convert.ToString(value);
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ConvertResult
        {
            get => lblConvertResult.Text;
            set => lblConvertResult.Text = value;
        }

        // Fields from form used in the Second UI tab(Interest Calculate)
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<InterestCalculateItem> InterestCalculateViewGridView
        {
            get => (List<InterestCalculateItem>)InterestCalculateView.DataSource;
            set => InterestCalculateView.DataSource = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal InitialAmount
        {
            get => Convert.ToDecimal(numInitialAmount.Text);
            set => numInitialAmount.Text = Convert.ToString(value);
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal InterestRate
        {
            get => Convert.ToDecimal(numInterestRate.Text);
            set => numInterestRate.Text = Convert.ToString(value);
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int InvestmentPeriodYears
        {
            get => Convert.ToInt32(numYear.Text);
            set => numYear.Text = Convert.ToString(value);
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal MoneyAddedPerMonth
        {
            get => Convert.ToDecimal(numMoneyAddedMonth.Text);
            set => numMoneyAddedMonth.Text = Convert.ToString(value);
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string InterestType 
        { 
            get => cmbInterestType.Text;
            set => cmbInterestType.Text = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal TotalInvested
        {
            get => Convert.ToDecimal(lblTotalInvested.Text);
            set => lblTotalInvested.Text = Convert.ToString(value);
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal TotalInterest
        {
            get => Convert.ToDecimal(lblTotalInterest.Text);
            set => lblTotalInterest.Text = Convert.ToString(value);
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal FinalAmount
        {
            get => Convert.ToDecimal(lblFutureValue.Text);
            set => lblFutureValue.Text = Convert.ToString(value);
        }
        public MainForm()
        {
            InitializeComponent();
            // Ensure the interest results grid auto-generates columns when a list is bound
            InterestCalculateView.AutoGenerateColumns = true;
            // Select a default interest type so Calculate uses a known mode
            if (cmbInterestType.Items.Count > 0 && string.IsNullOrEmpty(cmbInterestType.Text))
                cmbInterestType.SelectedIndex = 0;
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await Dispatcher.Instance.UpdateCurrencyRates();
            Dispatcher.Instance.LoadAllCurrencies();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            Dispatcher.Instance.ConvertCurrency();
        }

        private void btnUpdateRates_Click(object sender, EventArgs e)
        {
            // fire-and-forget is ok for a manual refresh from UI
            _ = Dispatcher.Instance.UpdateCurrencyRates();
        }

        private void btnCalculateInterest_Click(object sender, EventArgs e)
        {
            Dispatcher.Instance.UpdateInterestCalculateView();
        }

    }


}
