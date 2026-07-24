# Koinance

A real-time cryptocurrency dashboard built with WPF (.NET) and the Binance API. Tracks live prices, 24h % change, and volume for top coins by trading volume, with sorting and search.

## Features

- **Live updates** via Binance WebSocket — prices, 24h change, and volume refresh in real time, no polling
- **REST-powered coin list** sorted by trading volume on load
- **Sort/filter** by Gainers, Losers, or view all coins
- **Live search** by symbol
- *Dark*, **modern UI** with color-coded *gains/losses*

## Download

Grab the latest build from the [Releases page](https://github.com/CpSharp404/Koinance/releases/tag/v1.0) — no installation required, just unzip and run.

## Built with

- WPF (.NET)
- [Binance.Net](https://github.com/JKorf/Binance.Net) — REST + WebSocket client for the Binance API
