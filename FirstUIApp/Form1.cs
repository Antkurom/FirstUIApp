using System.ComponentModel;
namespace FirstUIApp
{

    public partial class MainForm : Form
    {
        private static MainForm _mainForm = null!;
        public static MainForm Instance
        {
            get
            {
                if (_mainForm == null)
                {
                    _mainForm = new MainForm();
                }

                return _mainForm;
            }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<ExchangeRate> ExchangeRatesGridView
        {
            get => (List<ExchangeRate>)dataGridView1.DataSource;
            set => dataGridView1.DataSource = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<ItemBudget> ItemBudgetGridView
        {
            get => (List<ItemBudget>)ItemHistoryDataGridView.DataSource;
            set => InterestCalculateView.DataSource = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<InterestCalculateItem> InterestCalculateViewGridView
        {
            get => (List<InterestCalculateItem>)InterestCalculateView.DataSource;
            set => InterestCalculateView.DataSource = value;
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
        public List<string> CurrencyComboBox3
        {
            get => (List<string>)cmbBudgetCurrency.DataSource;
            set => cmbBudgetCurrency.DataSource = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<string> CurrencyComboBox4
        {
            get => (List<string>)cmbPriceCurrency.DataSource;
            set => cmbPriceCurrency.DataSource = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<string> CurrencyComboBox5
        {
            get => (List<string>)cmbInvestmentCurrency.DataSource;
            set => cmbInvestmentCurrency.DataSource = value;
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

        public MainForm()
        {
            InitializeComponent();
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await Dispatcher.Instance.UpdateCurrencyRates();
            Dispatcher.Instance.LoadAllCurrencies();
        }

        private void btnAnalyzeInvestment_Click(object sender, EventArgs e)
        {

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

        private void btnCheckBudget_Click(object sender, EventArgs e)
        {

        }

        private void btnClearhistory_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculateInterest_Click(object sender, EventArgs e)
        {

        }

        private void btnInterestSchedule_Click(object sender, EventArgs e)
        {

        }
    }


}
