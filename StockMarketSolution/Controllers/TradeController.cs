using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Service;
using ServiceContracts;
using StockMarketSolution.Models;

namespace StockMarketSolution.Controllers
{
    public class TradeController : Controller
    {
        private readonly TradingOptions _options;

        private readonly IFinhubService _finhubService;
        private readonly IConfiguration _configuration;

        public TradeController(IOptions<TradingOptions> tradingOptions, IFinhubService finhubService, IConfiguration configuration)
        {
            _options = tradingOptions.Value;
            _finhubService = finhubService;
            _configuration = configuration;
        }

        [Route("/")]
        [Route("[action]")]
        [Route("~/[controller]")]
        public IActionResult Index()
        {
            //reset stock symbol if not exists
            if (string.IsNullOrEmpty(_options.DefaultStockSymbol))
                _options.DefaultStockSymbol = "MSFT";
            var companyProfileDictionary = _finhubService.GetCompanyProfile(_options.DefaultStockSymbol);

            //get stock price quotes from API server
            var stockQuoteDictionary = _finhubService.GetStockPriceQuote(_options.DefaultStockSymbol);


            //create model object
            StockTrade stockTrade = new StockTrade() { StockSymbol = _options.DefaultStockSymbol };

            //load data from finnHubService into model object
            if (companyProfileDictionary != null && stockQuoteDictionary != null)
            {
                stockTrade = new StockTrade() { StockSymbol = Convert.ToString(companyProfileDictionary["ticker"]), StockName = Convert.ToString(companyProfileDictionary["name"]), Price = Convert.ToDouble(stockQuoteDictionary["c"].ToString()) };
            }

            //Send Finnhub token to view
            ViewBag.FinnhubToken = _configuration["FinnhubToken"];

            return View(stockTrade);
        }
    }
}
