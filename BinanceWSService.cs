using Binance.Net.Clients;
using CryptoExchange.Net.Interfaces.Clients;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace SecondWPFProject.Services
{
    public class BinanceWSService
    {
        private readonly BinanceSocketClient _socket = new();

        public async Task ConnectToWSS(ObservableCollection<CoinData> coins)
        {
            List<string> symbolList = coins
                .Where(c => c.Symbol != null)
                .Select(c => c.Symbol!)
                .ToList();

            //Loop to get over SSL errors
            bool notConnected = true;
            int tryCount = 0;
            while(notConnected)
            {
                var subscribeToConnection = await _socket.SpotApi.ExchangeData.SubscribeToTickerUpdatesAsync(symbolList, data =>
                {
                    var ticker = data.Data;
                    var match = coins.FirstOrDefault(c => c.Symbol == ticker.Symbol);
                    if (match != null)
                    {
                        match.Price = ticker.LastPrice;
                        match.PriceChange = ticker.PriceChangePercent;
                        match.Volume = ticker.QuoteVolume;
                    }
                });
                if (subscribeToConnection.Success)
                {
                    notConnected = false;
                }
                else
                {
                    if (tryCount < 6)
                    {
                        await Task.Delay(1000);
                        tryCount++;
                    }
                    else 
                    {
                        notConnected = false;
                    }
                }
            }
        }
    }
    
}
