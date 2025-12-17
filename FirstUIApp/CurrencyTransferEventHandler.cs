using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Threading.Tasks;
using System.Linq;
using System.Net.Http;

namespace FirstUIApp
{
    internal class CurrencyTransferEventHandler
    {
        private static CurrencyTransferEventHandler _currencyTransferEventHandler = null!;
        private readonly MainForm _mainForm;        
        public static CurrencyTransferEventHandler Instance
        {
            get
            {
                if (_currencyTransferEventHandler == null)
                {
                    _currencyTransferEventHandler = new CurrencyTransferEventHandler();
                }

                return _currencyTransferEventHandler;
            }
        }
        private CurrencyTransferEventHandler()
        {
            _mainForm = MainForm.Instance;
        }
        public static async Task<List<ExchangeRate>> GetProducts()
        {
            IExchangeRateProvider provider = new EcbExchangeRateProvider();
            var eurRates = await provider.GetCurrencyLiveRatesAsync("EUR");
            return eurRates.ToList();
        }

        public async Task CurrencyRatesUpdate()
        {
            var rates = await GetProducts();
            _mainForm.ExchangeRatesGridView = rates;
        }
        static ExchangeRate FindRate(IList<ExchangeRate> rates, string currencyCode)
        {
            return rates.FirstOrDefault(r => r.CurrencyCode.Equals(currencyCode, StringComparison.InvariantCultureIgnoreCase));
        }
        public void CurrencyTransfer()
        {
            ExchangeRate fromRate = FindRate(_mainForm.ExchangeRatesGridView, _mainForm.FromCurrencyCode);
            ExchangeRate toRate = FindRate(_mainForm.ExchangeRatesGridView, _mainForm.ToCurrencyCode);
            decimal amount = _mainForm.AmountToConvert;

            // Validate rates
            if (fromRate == null || toRate == null)
            {
                _mainForm.ConvertResult = string.Empty;
                return;
            }

            if (fromRate.Value == 0m)
            {
                _mainForm.ConvertResult = "N/A";
                return;
            }

            // Calculate conversion
            decimal rawResult = amount / fromRate.Value * toRate.Value;

            // Round to 2 decimal places (use MidpointRounding.AwayFromZero for conventional financial rounding)
            decimal roundedResult = Math.Round(rawResult, 2, MidpointRounding.AwayFromZero);

            // Format with exactly two decimal places
            _mainForm.ConvertResult = roundedResult.ToString("F2", CultureInfo.InvariantCulture);
        }

    }
    public class ExchangeRate
    {
        public string CurrencyCode { get; set; }

        public decimal Value { get; set; }

        public DateTime LastModifiedDate { get; set; }

        public ExchangeRate()
        {
            Value = 1.0m;
        }

        public override string ToString()
        {
            return $"{CurrencyCode} : {Value}";
        }
    }

    public interface IExchangeRateProvider
    {
        Task<IList<ExchangeRate>> GetCurrencyLiveRatesAsync(string exchangeRateCurrencyCode);
    }

    public class EcbExchangeRateProvider : IExchangeRateProvider
    {
        public EcbExchangeRateProvider()
        {
        }

        public async Task<IList<ExchangeRate>> GetCurrencyLiveRatesAsync(string exchangeRateCurrencyCode)
        {
            if (string.IsNullOrEmpty(exchangeRateCurrencyCode))
                throw new ArgumentNullException(nameof(exchangeRateCurrencyCode), "Currency code cannot be null or empty");

            //add euro with rate 1
            var ratesToEuro = new List<ExchangeRate>
            {
                new ExchangeRate
                {
                    CurrencyCode = "EUR",
                    Value = 1,
                    LastModifiedDate = DateTime.UtcNow
                }
            };

            //get exchange rates to euro from European Central Bank
            try
            {
                var httpClient = new HttpClient();
                var stream = await httpClient.GetStreamAsync("http://www.ecb.int/stats/eurofxref/eurofxref-daily.xml");

                //load XML document
                var document = new XmlDocument();
                document.Load(stream);

                //add namespaces
                var namespaces = new XmlNamespaceManager(document.NameTable);
                namespaces.AddNamespace("ns", "http://www.ecb.int/vocabulary/2002-08-01/eurofxref");
                namespaces.AddNamespace("gesmes", "http://www.gesmes.org/xml/2002-08-01");

                //get daily rates
                var dailyRates = document.SelectSingleNode("gesmes:Envelope/ns:Cube/ns:Cube", namespaces);
                var updateDate = DateTime.UtcNow;

                if (dailyRates?.Attributes?["time"] != null)
                {
                    if (!DateTime.TryParseExact(dailyRates.Attributes["time"].Value, "yyyy-MM-dd", null, DateTimeStyles.None, out updateDate))
                        updateDate = DateTime.UtcNow;
                }

                if (dailyRates?.ChildNodes != null)
                {
                    foreach (XmlNode currency in dailyRates.ChildNodes)
                    {
                        //get rate
                        if (currency.Attributes?["rate"] == null || currency.Attributes?["currency"] == null)
                            continue;

                        if (!decimal.TryParse(currency.Attributes["rate"].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var currencyRate))
                            continue;

                        ratesToEuro.Add(new ExchangeRate()
                        {
                            CurrencyCode = currency.Attributes["currency"].Value,
                            Value = currencyRate,
                            LastModifiedDate = updateDate
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex} ECB exchange rate provider");
            }

            //return result for the euro
            if (exchangeRateCurrencyCode.Equals("eur", StringComparison.InvariantCultureIgnoreCase))
                return ratesToEuro;

            //use only currencies that are supported by ECB
            var exchangeRateCurrency = ratesToEuro.FirstOrDefault(rate => rate.CurrencyCode.Equals(exchangeRateCurrencyCode, StringComparison.InvariantCultureIgnoreCase));
            if (exchangeRateCurrency == null)
                throw new Exception("You can use ECB (European Central Bank) exchange rate provider only when the primary exchange rate currency is supported by ECB.");

            //return result for the selected (not euro) currency
            return ratesToEuro.Select(rate => new ExchangeRate
            {
                CurrencyCode = rate.CurrencyCode,
                Value = Math.Round(rate.Value / exchangeRateCurrency.Value, 4),
                LastModifiedDate = rate.LastModifiedDate
            }).ToList();
        }
    }
}
