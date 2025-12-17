namespace FirstUIApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            groupBox2 = new GroupBox();
            btnUpdateRates = new Button();
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            btnConvert = new Button();
            txtConvertAmount = new TextBox();
            cmbToCurrency = new ComboBox();
            cmbFromCurrency = new ComboBox();
            lblConvertResult = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            tabPage2 = new TabPage();
            groupBox4 = new GroupBox();
            ItemHistoryDataGridView = new DataGridView();
            btnClearhistory = new Button();
            groupBox3 = new GroupBox();
            MoneyLeftLable = new Label();
            RemainingMoneyLabel = new Label();
            label11 = new Label();
            textBox1 = new TextBox();
            progressBudget = new ProgressBar();
            numItemPrice = new NumericUpDown();
            label5 = new Label();
            btnCheckBudget = new Button();
            cmbPriceCurrency = new ComboBox();
            cmbBudgetCurrency = new ComboBox();
            numBudget = new NumericUpDown();
            label4 = new Label();
            tabPage3 = new TabPage();
            groupBox6 = new GroupBox();
            lblPercentageChange = new Label();
            lblROI = new Label();
            label10 = new Label();
            label9 = new Label();
            groupBox5 = new GroupBox();
            YearsPastNumUpDown = new NumericUpDown();
            label17 = new Label();
            btnAnalyzeInvestment = new Button();
            cmbInvestmentCurrency = new ComboBox();
            numCurrentValue = new NumericUpDown();
            numInitialInvestment = new NumericUpDown();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            tabPage4 = new TabPage();
            InterestCalculateView = new DataGridView();
            groupBox8 = new GroupBox();
            lblTotalInterest = new Label();
            lblFutureValue = new Label();
            label16 = new Label();
            label15 = new Label();
            groupBox7 = new GroupBox();
            btnInterestSchedule = new Button();
            btnCalculateInterest = new Button();
            label19 = new Label();
            cmbInterestType = new ComboBox();
            numYear = new NumericUpDown();
            numInterestRate = new NumericUpDown();
            numPrincipal = new NumericUpDown();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            richTextBox1 = new RichTextBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            tabPage2.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ItemHistoryDataGridView).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numItemPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBudget).BeginInit();
            tabPage3.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)YearsPastNumUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCurrentValue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numInitialInvestment).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)InterestCalculateView).BeginInit();
            groupBox8.SuspendLayout();
            groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numInterestRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrincipal).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(780, 321);
            tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            tabPage1.AccessibleName = "";
            tabPage1.Controls.Add(groupBox2);
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(772, 293);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Currency Converter";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnUpdateRates);
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Location = new Point(401, 20);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(350, 250);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Exchange Rates";
            // 
            // btnUpdateRates
            // 
            btnUpdateRates.AutoSize = true;
            btnUpdateRates.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnUpdateRates.Location = new Point(139, 213);
            btnUpdateRates.Name = "btnUpdateRates";
            btnUpdateRates.Size = new Size(86, 25);
            btnUpdateRates.TabIndex = 8;
            btnUpdateRates.Text = "Update Rates";
            btnUpdateRates.UseVisualStyleBackColor = true;
            btnUpdateRates.Click += btnUpdateRates_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(6, 22);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dataGridView1.Size = new Size(338, 185);
            dataGridView1.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnConvert);
            groupBox1.Controls.Add(txtConvertAmount);
            groupBox1.Controls.Add(cmbToCurrency);
            groupBox1.Controls.Add(cmbFromCurrency);
            groupBox1.Controls.Add(lblConvertResult);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(20, 20);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(350, 250);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "CurrencyConverter";
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(131, 170);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(92, 23);
            btnConvert.TabIndex = 7;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // txtConvertAmount
            // 
            txtConvertAmount.Location = new Point(123, 127);
            txtConvertAmount.Name = "txtConvertAmount";
            txtConvertAmount.Size = new Size(100, 23);
            txtConvertAmount.TabIndex = 6;
            txtConvertAmount.Text = "100";
            // 
            // cmbToCurrency
            // 
            cmbToCurrency.FormattingEnabled = true;
            cmbToCurrency.Location = new Point(198, 51);
            cmbToCurrency.Name = "cmbToCurrency";
            cmbToCurrency.Size = new Size(121, 23);
            cmbToCurrency.TabIndex = 5;
            // 
            // cmbFromCurrency
            // 
            cmbFromCurrency.FormattingEnabled = true;
            cmbFromCurrency.Location = new Point(32, 51);
            cmbFromCurrency.Name = "cmbFromCurrency";
            cmbFromCurrency.Size = new Size(121, 23);
            cmbFromCurrency.TabIndex = 4;
            // 
            // lblConvertResult
            // 
            lblConvertResult.AutoSize = true;
            lblConvertResult.Location = new Point(155, 221);
            lblConvertResult.Name = "lblConvertResult";
            lblConvertResult.Size = new Size(39, 15);
            lblConvertResult.TabIndex = 3;
            lblConvertResult.Text = "Result";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(198, 26);
            label3.Name = "label3";
            label3.Size = new Size(71, 15);
            label3.TabIndex = 2;
            label3.Text = "To Currency";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(123, 94);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 1;
            label2.Text = "Amount";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 26);
            label1.Name = "label1";
            label1.Size = new Size(86, 15);
            label1.TabIndex = 0;
            label1.Text = "From Currency";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(groupBox4);
            tabPage2.Controls.Add(groupBox3);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(772, 293);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Budget Calculator";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(ItemHistoryDataGridView);
            groupBox4.Controls.Add(btnClearhistory);
            groupBox4.Location = new Point(400, 20);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(350, 250);
            groupBox4.TabIndex = 1;
            groupBox4.TabStop = false;
            groupBox4.Text = "Item History";
            // 
            // ItemHistoryDataGridView
            // 
            ItemHistoryDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ItemHistoryDataGridView.Location = new Point(0, 37);
            ItemHistoryDataGridView.Name = "ItemHistoryDataGridView";
            ItemHistoryDataGridView.Size = new Size(350, 178);
            ItemHistoryDataGridView.TabIndex = 6;
            // 
            // btnClearhistory
            // 
            btnClearhistory.Location = new Point(132, 221);
            btnClearhistory.Name = "btnClearhistory";
            btnClearhistory.Size = new Size(85, 23);
            btnClearhistory.TabIndex = 5;
            btnClearhistory.Text = "Clear History";
            btnClearhistory.UseVisualStyleBackColor = true;
            btnClearhistory.Click += btnClearhistory_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(MoneyLeftLable);
            groupBox3.Controls.Add(RemainingMoneyLabel);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(textBox1);
            groupBox3.Controls.Add(progressBudget);
            groupBox3.Controls.Add(numItemPrice);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(btnCheckBudget);
            groupBox3.Controls.Add(cmbPriceCurrency);
            groupBox3.Controls.Add(cmbBudgetCurrency);
            groupBox3.Controls.Add(numBudget);
            groupBox3.Controls.Add(label4);
            groupBox3.Location = new Point(20, 20);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(350, 250);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Budget Comparison";
            // 
            // MoneyLeftLable
            // 
            MoneyLeftLable.AutoSize = true;
            MoneyLeftLable.Location = new Point(88, 225);
            MoneyLeftLable.Name = "MoneyLeftLable";
            MoneyLeftLable.Size = new Size(64, 15);
            MoneyLeftLable.TabIndex = 11;
            MoneyLeftLable.Text = "Money left";
            // 
            // RemainingMoneyLabel
            // 
            RemainingMoneyLabel.AutoSize = true;
            RemainingMoneyLabel.Location = new Point(87, 225);
            RemainingMoneyLabel.Name = "RemainingMoneyLabel";
            RemainingMoneyLabel.Size = new Size(0, 15);
            RemainingMoneyLabel.TabIndex = 10;
            RemainingMoneyLabel.Visible = false;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(18, 137);
            label11.Name = "label11";
            label11.Size = new Size(93, 15);
            label11.TabIndex = 9;
            label11.Text = "Item description";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(117, 134);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(197, 23);
            textBox1.TabIndex = 8;
            // 
            // progressBudget
            // 
            progressBudget.Location = new Point(176, 221);
            progressBudget.Name = "progressBudget";
            progressBudget.Size = new Size(100, 23);
            progressBudget.TabIndex = 7;
            // 
            // numItemPrice
            // 
            numItemPrice.DecimalPlaces = 2;
            numItemPrice.Location = new Point(191, 40);
            numItemPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numItemPrice.Name = "numItemPrice";
            numItemPrice.Size = new Size(120, 23);
            numItemPrice.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(216, 19);
            label5.Name = "label5";
            label5.Size = new Size(60, 15);
            label5.TabIndex = 0;
            label5.Text = "Item Price";
            // 
            // btnCheckBudget
            // 
            btnCheckBudget.Location = new Point(117, 177);
            btnCheckBudget.Name = "btnCheckBudget";
            btnCheckBudget.Size = new Size(100, 23);
            btnCheckBudget.TabIndex = 4;
            btnCheckBudget.Text = "Check Budget";
            btnCheckBudget.UseVisualStyleBackColor = true;
            btnCheckBudget.Click += btnCheckBudget_Click;
            // 
            // cmbPriceCurrency
            // 
            cmbPriceCurrency.FormattingEnabled = true;
            cmbPriceCurrency.Items.AddRange(new object[] { "USD", "EUR", "GBP", "JPY", "CAD" });
            cmbPriceCurrency.Location = new Point(190, 82);
            cmbPriceCurrency.Name = "cmbPriceCurrency";
            cmbPriceCurrency.Size = new Size(121, 23);
            cmbPriceCurrency.TabIndex = 3;
            // 
            // cmbBudgetCurrency
            // 
            cmbBudgetCurrency.FormattingEnabled = true;
            cmbBudgetCurrency.Location = new Point(22, 82);
            cmbBudgetCurrency.Name = "cmbBudgetCurrency";
            cmbBudgetCurrency.Size = new Size(121, 23);
            cmbBudgetCurrency.TabIndex = 2;
            // 
            // numBudget
            // 
            numBudget.DecimalPlaces = 2;
            numBudget.Location = new Point(22, 40);
            numBudget.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numBudget.Name = "numBudget";
            numBudget.Size = new Size(120, 23);
            numBudget.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 19);
            label4.Name = "label4";
            label4.Size = new Size(72, 15);
            label4.TabIndex = 0;
            label4.Text = "Your Budget";
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(groupBox6);
            tabPage3.Controls.Add(groupBox5);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(772, 293);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Investment Calculator";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(lblPercentageChange);
            groupBox6.Controls.Add(lblROI);
            groupBox6.Controls.Add(label10);
            groupBox6.Controls.Add(label9);
            groupBox6.Location = new Point(400, 20);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(350, 250);
            groupBox6.TabIndex = 1;
            groupBox6.TabStop = false;
            groupBox6.Text = "Investment Result";
            // 
            // lblPercentageChange
            // 
            lblPercentageChange.AutoSize = true;
            lblPercentageChange.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPercentageChange.Location = new Point(224, 138);
            lblPercentageChange.Name = "lblPercentageChange";
            lblPercentageChange.Size = new Size(14, 15);
            lblPercentageChange.TabIndex = 4;
            lblPercentageChange.Text = "0";
            // 
            // lblROI
            // 
            lblROI.AutoSize = true;
            lblROI.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblROI.Location = new Point(224, 101);
            lblROI.Name = "lblROI";
            lblROI.Size = new Size(14, 15);
            lblROI.TabIndex = 3;
            lblROI.Text = "0";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(70, 138);
            label10.Name = "label10";
            label10.Size = new Size(113, 15);
            label10.TabIndex = 1;
            label10.Text = "Percentage Change:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(59, 101);
            label9.Name = "label9";
            label9.Size = new Size(124, 15);
            label9.TabIndex = 0;
            label9.Text = "Return on Investment:";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(YearsPastNumUpDown);
            groupBox5.Controls.Add(label17);
            groupBox5.Controls.Add(btnAnalyzeInvestment);
            groupBox5.Controls.Add(cmbInvestmentCurrency);
            groupBox5.Controls.Add(numCurrentValue);
            groupBox5.Controls.Add(numInitialInvestment);
            groupBox5.Controls.Add(label8);
            groupBox5.Controls.Add(label7);
            groupBox5.Controls.Add(label6);
            groupBox5.Location = new Point(20, 20);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(350, 250);
            groupBox5.TabIndex = 0;
            groupBox5.TabStop = false;
            groupBox5.Text = "Investment Analysis";
            // 
            // YearsPastNumUpDown
            // 
            YearsPastNumUpDown.Location = new Point(22, 161);
            YearsPastNumUpDown.Name = "YearsPastNumUpDown";
            YearsPastNumUpDown.Size = new Size(120, 23);
            YearsPastNumUpDown.TabIndex = 8;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(50, 127);
            label17.Name = "label17";
            label17.Size = new Size(59, 15);
            label17.TabIndex = 7;
            label17.Text = "Years past";
            // 
            // btnAnalyzeInvestment
            // 
            btnAnalyzeInvestment.Location = new Point(100, 210);
            btnAnalyzeInvestment.Name = "btnAnalyzeInvestment";
            btnAnalyzeInvestment.Size = new Size(121, 23);
            btnAnalyzeInvestment.TabIndex = 6;
            btnAnalyzeInvestment.Text = "Analyze Investment";
            btnAnalyzeInvestment.UseVisualStyleBackColor = true;
            btnAnalyzeInvestment.Click += btnAnalyzeInvestment_Click;
            // 
            // cmbInvestmentCurrency
            // 
            cmbInvestmentCurrency.FormattingEnabled = true;
            cmbInvestmentCurrency.Location = new Point(208, 160);
            cmbInvestmentCurrency.Name = "cmbInvestmentCurrency";
            cmbInvestmentCurrency.Size = new Size(120, 23);
            cmbInvestmentCurrency.TabIndex = 5;
            // 
            // numCurrentValue
            // 
            numCurrentValue.DecimalPlaces = 2;
            numCurrentValue.Location = new Point(208, 81);
            numCurrentValue.Name = "numCurrentValue";
            numCurrentValue.Size = new Size(120, 23);
            numCurrentValue.TabIndex = 4;
            // 
            // numInitialInvestment
            // 
            numInitialInvestment.DecimalPlaces = 2;
            numInitialInvestment.Location = new Point(22, 81);
            numInitialInvestment.Name = "numInitialInvestment";
            numInitialInvestment.Size = new Size(120, 23);
            numInitialInvestment.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(240, 127);
            label8.Name = "label8";
            label8.Size = new Size(55, 15);
            label8.TabIndex = 2;
            label8.Text = "Currency";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(227, 45);
            label7.Name = "label7";
            label7.Size = new Size(78, 15);
            label7.TabIndex = 1;
            label7.Text = "Current Value";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(32, 42);
            label6.Name = "label6";
            label6.Size = new Size(98, 15);
            label6.TabIndex = 0;
            label6.Text = "Initial Investment";
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(InterestCalculateView);
            tabPage4.Controls.Add(groupBox8);
            tabPage4.Controls.Add(groupBox7);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(772, 293);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Interest Calculator";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // InterestCalculateView
            // 
            InterestCalculateView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            InterestCalculateView.Location = new Point(400, 66);
            InterestCalculateView.Name = "InterestCalculateView";
            InterestCalculateView.RowHeadersVisible = false;
            InterestCalculateView.ScrollBars = ScrollBars.Vertical;
            InterestCalculateView.SelectionMode = DataGridViewSelectionMode.CellSelect;
            InterestCalculateView.Size = new Size(350, 198);
            InterestCalculateView.TabIndex = 4;
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(lblTotalInterest);
            groupBox8.Controls.Add(lblFutureValue);
            groupBox8.Controls.Add(label16);
            groupBox8.Controls.Add(label15);
            groupBox8.ImeMode = ImeMode.Off;
            groupBox8.Location = new Point(400, 20);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(350, 250);
            groupBox8.TabIndex = 1;
            groupBox8.TabStop = false;
            groupBox8.Text = "Interest Results";
            // 
            // lblTotalInterest
            // 
            lblTotalInterest.AutoSize = true;
            lblTotalInterest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalInterest.Location = new Point(288, 19);
            lblTotalInterest.Name = "lblTotalInterest";
            lblTotalInterest.Size = new Size(14, 15);
            lblTotalInterest.TabIndex = 3;
            lblTotalInterest.Text = "0";
            // 
            // lblFutureValue
            // 
            lblFutureValue.AutoSize = true;
            lblFutureValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFutureValue.Location = new Point(111, 19);
            lblFutureValue.Name = "lblFutureValue";
            lblFutureValue.Size = new Size(14, 15);
            lblFutureValue.TabIndex = 2;
            lblFutureValue.Text = "0";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(195, 19);
            label16.Name = "label16";
            label16.Size = new Size(78, 15);
            label16.TabIndex = 1;
            label16.Text = "Total Interest:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(19, 19);
            label15.Name = "label15";
            label15.Size = new Size(75, 15);
            label15.TabIndex = 0;
            label15.Text = "Future Value:";
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(btnInterestSchedule);
            groupBox7.Controls.Add(btnCalculateInterest);
            groupBox7.Controls.Add(label19);
            groupBox7.Controls.Add(cmbInterestType);
            groupBox7.Controls.Add(numYear);
            groupBox7.Controls.Add(numInterestRate);
            groupBox7.Controls.Add(numPrincipal);
            groupBox7.Controls.Add(label14);
            groupBox7.Controls.Add(label13);
            groupBox7.Controls.Add(label12);
            groupBox7.Location = new Point(20, 20);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(350, 250);
            groupBox7.TabIndex = 0;
            groupBox7.TabStop = false;
            groupBox7.Text = "Interest Calculation";
            // 
            // btnInterestSchedule
            // 
            btnInterestSchedule.Location = new Point(197, 189);
            btnInterestSchedule.Name = "btnInterestSchedule";
            btnInterestSchedule.Size = new Size(121, 23);
            btnInterestSchedule.TabIndex = 9;
            btnInterestSchedule.Text = "Payment Schedule";
            btnInterestSchedule.UseVisualStyleBackColor = true;
            btnInterestSchedule.Click += btnInterestSchedule_Click;
            // 
            // btnCalculateInterest
            // 
            btnCalculateInterest.Location = new Point(27, 189);
            btnCalculateInterest.Name = "btnCalculateInterest";
            btnCalculateInterest.Size = new Size(118, 23);
            btnCalculateInterest.TabIndex = 8;
            btnCalculateInterest.Text = "Calculate Interest";
            btnCalculateInterest.UseVisualStyleBackColor = true;
            btnCalculateInterest.Click += btnCalculateInterest_Click;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(215, 104);
            label19.Name = "label19";
            label19.Size = new Size(74, 15);
            label19.TabIndex = 7;
            label19.Text = "Interest Type";
            // 
            // cmbInterestType
            // 
            cmbInterestType.FormattingEnabled = true;
            cmbInterestType.Items.AddRange(new object[] { "Simple", "Compound" });
            cmbInterestType.Location = new Point(197, 131);
            cmbInterestType.Name = "cmbInterestType";
            cmbInterestType.Size = new Size(121, 23);
            cmbInterestType.TabIndex = 6;
            // 
            // numYear
            // 
            numYear.Location = new Point(26, 131);
            numYear.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numYear.Name = "numYear";
            numYear.Size = new Size(120, 23);
            numYear.TabIndex = 5;
            // 
            // numInterestRate
            // 
            numInterestRate.DecimalPlaces = 2;
            numInterestRate.Location = new Point(197, 55);
            numInterestRate.Name = "numInterestRate";
            numInterestRate.Size = new Size(120, 23);
            numInterestRate.TabIndex = 4;
            // 
            // numPrincipal
            // 
            numPrincipal.DecimalPlaces = 2;
            numPrincipal.Location = new Point(25, 55);
            numPrincipal.Name = "numPrincipal";
            numPrincipal.Size = new Size(120, 23);
            numPrincipal.TabIndex = 3;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(28, 104);
            label14.Name = "label14";
            label14.Size = new Size(104, 15);
            label14.TabIndex = 2;
            label14.Text = "Time Period (year)";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(205, 31);
            label13.Name = "label13";
            label13.Size = new Size(93, 15);
            label13.TabIndex = 1;
            label13.Text = "Interest Rate (%)";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(27, 31);
            label12.Name = "label12";
            label12.Size = new Size(100, 15);
            label12.TabIndex = 0;
            label12.Text = "Principal Amount";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(463, 51);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(0, 0);
            richTextBox1.TabIndex = 3;
            richTextBox1.Text = "";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(778, 319);
            Controls.Add(richTextBox1);
            Controls.Add(tabControl1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Currency Finance Manager";
            Load += MainForm_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tabPage2.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ItemHistoryDataGridView).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numItemPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBudget).EndInit();
            tabPage3.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)YearsPastNumUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCurrentValue).EndInit();
            ((System.ComponentModel.ISupportInitialize)numInitialInvestment).EndInit();
            tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)InterestCalculateView).EndInit();
            groupBox8.ResumeLayout(false);
            groupBox8.PerformLayout();
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)numInterestRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrincipal).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private GroupBox groupBox1;
        private ComboBox cmbToCurrency;
        private ComboBox cmbFromCurrency;
        private Label lblConvertResult;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnUpdateRates;
        private Button btnConvert;
        private TextBox txtConvertAmount;
        private RichTextBox richTextBox1;
        private GroupBox groupBox2;
        private DataGridView dataGridView1;
        private GroupBox groupBox4;
        private Label label5;
        private GroupBox groupBox3;
        private ComboBox cmbPriceCurrency;
        private ComboBox cmbBudgetCurrency;
        private NumericUpDown numBudget;
        private Label label4;
        private Button btnCheckBudget;
        private Button btnClearhistory;
        private NumericUpDown numItemPrice;
        private ProgressBar progressBudget;
        private GroupBox groupBox6;
        private GroupBox groupBox5;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label lblPercentageChange;
        private Label lblROI;
        private Label label10;
        private Label label9;
        private ComboBox cmbInvestmentCurrency;
        private NumericUpDown numCurrentValue;
        private NumericUpDown numInitialInvestment;
        private Button btnAnalyzeInvestment;
        private GroupBox groupBox8;
        private GroupBox groupBox7;
        private Label lblTotalInterest;
        private Label lblFutureValue;
        private Label label16;
        private Label label15;
        private Label label19;
        private ComboBox cmbInterestType;
        private NumericUpDown numYear;
        private NumericUpDown numInterestRate;
        private NumericUpDown numPrincipal;
        private Label label14;
        private Label label13;
        private Label label12;
        private Button btnInterestSchedule;
        private Button btnCalculateInterest;
        private DataGridView InterestCalculateView;
        private Label label11;
        private TextBox textBox1;
        private DataGridView ItemHistoryDataGridView;
        private Label label17;
        private NumericUpDown YearsPastNumUpDown;
        private Label RemainingMoneyLabel;
        private Label MoneyLeftLable;
    }
}
