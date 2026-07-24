using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Security.RightsManagement;
using System.Text;
using Binance.Net.Clients;
using Binance.Net.Interfaces;

namespace SecondWPFProject.Services
{
    public class CoinData : INotifyPropertyChanged
    {
        //Get and Set Symbol 
        private string? _symbol;
        public string? Symbol
        {
            get => _symbol;
            set { _symbol = value; OnPropertyChanged(); }
        }
        
        //Get and Set Volume
        private decimal _volume;
        public decimal Volume
        {
            get => _volume;
            set { _volume = value; OnPropertyChanged(); }
        }

        //Get and Set Price
        private decimal _price;
        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); }
        }

        //Get and Set Price Change 24hr
        private decimal _priceChange;
        public decimal PriceChange
        {
            get => _priceChange;
            set { _priceChange = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
    public class BinanceService
    {
        private readonly BinanceRestClient _client = new();
        public async Task<List<CoinData>> GetData()
        {
            // Instantiate Client and List
            List<CoinData> listOfCoins = new List<CoinData>();

            //Get Data and Loop through SSL exceptions
            int countTry = 0;
            bool noData = true;
            while (noData)
            {
                var responseData = await _client.SpotApi.ExchangeData.GetTickersAsync();
                if (responseData != null && responseData.Success)
                {
                    var usdtPairs = responseData.Data.Where(data => data.Symbol.EndsWith("USDT") && data.Symbol != "币安人生USDT" && data.QuoteVolume != 0);
                    foreach (var coin in usdtPairs)
                    {
                        CoinData coinData = new CoinData();
                        coinData.Symbol = coin.Symbol;
                        coinData.Volume = coin.QuoteVolume;
                        listOfCoins.Add(coinData);
                    }
                    // Sort By Highest Volume
                    listOfCoins = listOfCoins.OrderByDescending(c => c.Volume).Take(200).ToList();
                    noData = false;
                }
                else
                {
                    if (countTry < 6)
                    {
                        await Task.Delay(2000);
                        countTry++;
                    }
                    else
                    {
                        noData = false;
                    }
                }
            }
            return listOfCoins;
        }
    }
}
