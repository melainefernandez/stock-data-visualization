# 📈 Stock Data Visualization & Analysis App

A Windows desktop application for real-time stock data ingestion, 
visualization, and candlestick pattern recognition. Built with C# and .NET.

## Features
- Interactive candlestick charts with OHLC data rendering
- 15+ candlestick pattern recognizers (Doji, Engulfing, Harami, 
  Marubozu, Hammer, and more)
- Bullish and bearish pattern detection using OOP pattern recognition engine
- Multi-stock filtering and comparative trend analysis
- Smart candlestick abstraction layer for extended pattern logic

## Architecture
- `aCandlestick.cs` — Base candlestick data model (OHLC)
- `aSmartCandlestick.cs` — Extended model with computed indicators
- `Recognizer.cs` — Abstract base class for all pattern recognizers
- `Recognizer_*.cs` — Individual pattern implementations (15+ patterns)
- `Form_home.cs` / `Form_Display.cs` — UI and chart rendering

## Tech Stack
`C#` `.NET` `Windows Forms` `Visual Studio`

## How to Run
1. Clone the repo
2. Open `Project_3.sln` in Visual Studio
3. Build and run — load a CSV stock file to begin analysis
