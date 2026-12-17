# ![Lighter.Net](https://raw.githubusercontent.com/JKorf/Lighter.Net/main/Lighter.Net/Icon/icon.png) Lighter.Net  

[![.NET](https://img.shields.io/github/actions/workflow/status/JKorf/Lighter.Net/dotnet.yml?style=for-the-badge)](https://github.com/JKorf/Lighter.Net/actions/workflows/dotnet.yml) ![License](https://img.shields.io/github/license/JKorf/Lighter.Net?style=for-the-badge)
![Since](https://img.shields.io/badge/since-2026-brightgreen?style=for-the-badge)

[![Docs](https://img.shields.io/badge/Docs-Lighter.Net-1b7f50?style=for-the-badge)](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=Lighter.Net)

Lighter.Net is a client library for accessing the [Lighter DEX REST and Websocket API](https://apidocs.lighter.xyz/docs/get-started). 

## Features
* Response data is mapped to descriptive models
* Input parameters and response values are mapped to discriptive enum values where possible
* High performance
* Automatic websocket (re)connection management 
* Client side rate limiting 
* Client side order book implementation
* Support for managing different accounts
* Extensive logging
* Support for different environments
* Easy integration with other exchange clients based on the CryptoExchange.Net base library
* Native AOT support

## Documentation

The [Lighter.Net documentation](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=Lighter.Net) is the main resource for installing, configuring, and using the library.

| Resource | Description |
|--|--|
| [Client guide](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=Lighter.Net) | Installation, REST and WebSocket clients, authentication, dependency injection, error handling, and advanced features |
| [Examples](https://cryptoexchange.jkorf.dev/docs/exchange-clients/examples?library=Lighter.Net) | Common REST and WebSocket operations |
| [API reference](https://cryptoexchange.jkorf.dev/docs/exchange-clients/reference?library=Lighter.Net) | Client interfaces, methods, and properties |
| [Shared API guide](https://cryptoexchange.jkorf.dev/docs/shared-api) | Common interfaces and models for working with multiple exchanges |

## Supported Frameworks
The library is targeting both `.NET Standard 2.0` and `.NET Standard 2.1` for optimal compatibility, as well as the latest dotnet versions to use the latest framework features.

|.NET implementation|Version Support|
|--|--|
|.NET Core|`2.0` and higher|
|.NET Framework|`4.6.1` and higher|
|Mono|`5.4` and higher|
|Xamarin.iOS|`10.14` and higher|
|Xamarin.Android|`8.0` and higher|
|UWP|`10.0.16299` and higher|
|Unity|`2018.1` and higher|

## Install the library

### NuGet 
[![NuGet version](https://img.shields.io/nuget/v/JKorf.Lighter.net.svg?style=for-the-badge)](https://www.nuget.org/packages/JKorf.Lighter.Net)  [![Nuget downloads](https://img.shields.io/nuget/dt/JKorf.Lighter.Net.svg?style=for-the-badge)](https://www.nuget.org/packages/JKorf.Lighter.Net)

	dotnet add package JKorf.Lighter.Net
	
### GitHub packages
Lighter.Net is available on [GitHub packages](https://github.com/JKorf/Lighter.Net/pkgs/nuget/Lighter.Net). You'll need to add `https://nuget.pkg.github.com/JKorf/index.json` as a NuGet package source.

### Download release
[![GitHub Release](https://img.shields.io/github/v/release/JKorf/Lighter.Net?style=for-the-badge&label=GitHub)](https://github.com/JKorf/Lighter.Net/releases)

The NuGet package files are added along side the source with the latest GitHub release which can found [here](https://github.com/JKorf/Lighter.Net/releases).

## How to use
*Basic request:* 
```csharp
// Get the ETH/USDC ticker via rest request
var restClient = new LighterRestClient();
var tickerResult = await restClient.ExchangeApi.ExchangeData.GetSymbolDetailsAsync("ETH/USDC");
if (!tickerResult.Success)
{
    Console.WriteLine($"Error: {tickerResult.Error}");
    return;
}

var lastPrice = tickerResult.Data.SpotSymbols[0].LastPrice;
```

*Placing orders:*
```csharp
var restClient = new LighterRestClient(opts => {
    // The API secret should be Shnorr key, not an ECDSA key. Make sure to disable ECDSA when creating the API key via the web UI
    opts.ApiCredentials = new LighterCredentials(EthKey.FromPrivateKey("KEY"), 123, 5, "APISECRET");
});

// Note that a success result means the transaction was accepted, not that it succeeded

// Market buy
var marketBuyTx = await lighterRestClient.ExchangeApi.Trading.PlaceOrderAsync(
    "ETH",
    OrderSide.Buy,
    OrderType.Market,
    0.01m,
    0,
    TimeInForce.ImmediateOrCancel);

// Limit buy
var limitBuyTx = await lighterRestClient.ExchangeApi.Trading.PlaceOrderAsync(
    "ETH",
    OrderSide.Buy,
    OrderType.Limit,
    0.01m,
    1690,
    TimeInForce.GoodTillTime);

// Stop loss
var stopLossTx = await lighterRestClient.ExchangeApi.Trading.PlaceOrderAsync(
    "ETH",
    OrderSide.Sell,
    OrderType.StopLoss,
    0,
    0,
    TimeInForce.ImmediateOrCancel,
    reduceOnly: true,
    triggerPrice: 1500m);

// Take profit
var takeProfitTx = await lighterRestClient.ExchangeApi.Trading.PlaceOrderAsync(
    "ETH",
    OrderSide.Sell,
    OrderType.TakeProfit,
    0,
    0,
    TimeInForce.ImmediateOrCancel,
    reduceOnly: true,
    triggerPrice: 2000m);

// Limit order with stop loss and take profit
var groupedTx = await lighterRestClient.ExchangeApi.Trading.PlaceGroupedOrdersAsync(
    OrderGrouping.Otoco,
    [
        new LighterOrderRequest
        {
            Symbol = "ETH",
            Side = OrderSide.Buy,
            OrderType = OrderType.Limit,
            Price = 1710m,
            Quantity = 0.001m,
            TimeInForce = TimeInForce.ImmediateOrCancel
        },
        new LighterOrderRequest
        {
            Symbol = "ETH",
            Side = OrderSide.Sell,
            OrderType = OrderType.TakeProfit,
            TriggerPrice = 1715m,
            Price = 0,
            Quantity = 0,
            ReduceOnly = true,
            TimeInForce = TimeInForce.ImmediateOrCancel
        },
        new LighterOrderRequest
        {
            Symbol = "ETH",
            Side = OrderSide.Sell,
            OrderType = OrderType.StopLoss,
            TriggerPrice = 1700m,
            Price = 0,
            Quantity = 0,
            ReduceOnly = true,
            TimeInForce = TimeInForce.ImmediateOrCancel
        }
    ]);
```

*WebSocket subscription:* 
```csharp
// Subscribe to ETH/USDC ticker updates via the websocket API
var socketClient = new LighterSocketClient();
var tickerSubscriptionResult = socketClient.ExchangeApi.ExchangeData.SubscribeToSpotTickerUpdatesAsync("ETH/USDC", (update) =>
{
    var lastPrice = update.Data.Ticker.LastPrice;
});
```

For more examples and explanations, continue with the [Lighter.Net documentation](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=Lighter.Net) or browse the [compilable repository examples](https://github.com/JKorf/Lighter.Net/tree/main/Examples).

**NOTE**  
Lighter.Net uses the Integrator Code mechanism for Lighter, which means that an additional 1bps / 0.01% fee is charged on top of orders placed with the library to fund development. This is entirely optional and can be disabled in the client options by setting `IntegratorFeePercentage` to `0` or `null` in the client options.

## AI / LLM documentation

- [Consumer skill](.claude/skills/lighter-net/SKILL.md): library usage and API references.
- [Repository development](AGENTS.md): implementation and validation instructions.
- [Documentation index](llms.txt): local discovery links.
- [Compilable examples](Examples/ai-friendly/): complete consumer programs.

## Shared / unified API

The CryptoExchange.Net [Shared API V2](https://cryptoexchange.jkorf.dev/docs/shared-api) provides exchange-agnostic interfaces and models for common operations such as retrieving tickers, order books and balances, placing orders, and subscribing to market updates.

V2 uses a strict interface per capability. The `SharedApi` property on each API surface therefore exposes only the operations or subscriptions that surface actually supports. `ILighterSharedApiClient` groups the exchange's Shared API surfaces for dependency injection and runtime capability lookup.

### Access a strict capability

```csharp
using Lighter.Net.Clients;
using CryptoExchange.Net.SharedApis;

using var restClient = new LighterRestClient();
IGetTickerRest tickerClient = restClient.ExchangeApi.SharedApi;

var symbol = new SharedSymbol(TradingMode.Spot, "ETH", "USDT");
var result = await tickerClient.GetTickerAsync(
    new GetTickerRequest(symbol));

if (!result.Success)
{
    Console.WriteLine(result.Error);
    return;
}

Console.WriteLine(result.Data.LastPrice);
```

The request and response models belong to `CryptoExchange.Net.SharedApis`, so the same operation can accept another exchange's `IGetTickerRest` implementation. When using dependency injection, inject `ILighterSharedApiClient` to access all of the exchange's Shared API surfaces or inject a capability such as `IGetTickerRest` directly. Use `GetCapability` on the aggregate when the operation, transport, or trading mode is selected at runtime.

## CryptoExchange.Net
Lighter.Net is based on the [CryptoExchange.Net](https://github.com/JKorf/CryptoExchange.Net) base library. Other exchange API implementations based on the CryptoExchange.Net base library are available and follow the same logic.

CryptoExchange.Net also provides [shared access to different exchange APIs](https://cryptoexchange.jkorf.dev/docs/shared-api).

|Exchange|Repository|Nuget|
|--|--|--|
|Aster|[JKorf/Aster.Net](https://github.com/JKorf/Aster.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Aster.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Aster.Net)|
|Binance|[JKorf/Binance.Net](https://github.com/JKorf/Binance.Net)|[![Nuget version](https://img.shields.io/nuget/v/Binance.net.svg?style=flat-square)](https://www.nuget.org/packages/Binance.Net)|
|BingX|[JKorf/BingX.Net](https://github.com/JKorf/BingX.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.BingX.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.BingX.Net)|
|Bitfinex|[JKorf/Bitfinex.Net](https://github.com/JKorf/Bitfinex.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bitfinex.net.svg?style=flat-square)](https://www.nuget.org/packages/Bitfinex.Net)|
|Bitget|[JKorf/Bitget.Net](https://github.com/JKorf/Bitget.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.Bitget.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.Bitget.Net)|
|Bitstamp|[JKorf/Bitstamp.Net](https://github.com/JKorf/Bitstamp.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bitstamp.Net.svg?style=flat-square)](https://www.nuget.org/packages/Bitstamp.Net)|
|Bitunix|[JKorf/Bitunix.Net](https://github.com/JKorf/Bitunix.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bitunix.Net.svg?style=flat-square)](https://www.nuget.org/packages/Bitunix.Net)|
|Bitvavo|[JKorf/Bitvavo.Net](https://github.com/JKorf/Bitvavo.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Bitvavo.Net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Bitvavo.Net)|
|BloFin|[JKorf/BloFin.Net](https://github.com/JKorf/BloFin.Net)|[![Nuget version](https://img.shields.io/nuget/v/BloFin.net.svg?style=flat-square)](https://www.nuget.org/packages/BloFin.Net)|
|Bybit|[JKorf/Bybit.Net](https://github.com/JKorf/Bybit.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bybit.net.svg?style=flat-square)](https://www.nuget.org/packages/Bybit.Net)|
|Coinbase|[JKorf/Coinbase.Net](https://github.com/JKorf/Coinbase.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Coinbase.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Coinbase.Net)|
|CoinGecko|[JKorf/CoinGecko.Net](https://github.com/JKorf/CoinGecko.Net)|[![Nuget version](https://img.shields.io/nuget/v/CoinGecko.net.svg?style=flat-square)](https://www.nuget.org/packages/CoinGecko.Net)|
|CoinW|[JKorf/CoinW.Net](https://github.com/JKorf/CoinW.Net)|[![Nuget version](https://img.shields.io/nuget/v/CoinW.net.svg?style=flat-square)](https://www.nuget.org/packages/CoinW.Net)|
|Crypto.com|[JKorf/CryptoCom.Net](https://github.com/JKorf/CryptoCom.Net)|[![Nuget version](https://img.shields.io/nuget/v/CryptoCom.net.svg?style=flat-square)](https://www.nuget.org/packages/CryptoCom.Net)|
|DeepCoin|[JKorf/DeepCoin.Net](https://github.com/JKorf/DeepCoin.Net)|[![Nuget version](https://img.shields.io/nuget/v/DeepCoin.net.svg?style=flat-square)](https://www.nuget.org/packages/DeepCoin.Net)|
|Gate.io|[JKorf/GateIo.Net](https://github.com/JKorf/GateIo.Net)|[![Nuget version](https://img.shields.io/nuget/v/GateIo.net.svg?style=flat-square)](https://www.nuget.org/packages/GateIo.Net)|
|HTX|[JKorf/HTX.Net](https://github.com/JKorf/HTX.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.HTX.net.svg?style=flat-square)](https://www.nuget.org/packages/Jkorf.HTX.Net)|
|HyperLiquid|[JKorf/HyperLiquid.Net](https://github.com/JKorf/HyperLiquid.Net)|[![Nuget version](https://img.shields.io/nuget/v/HyperLiquid.Net.svg?style=flat-square)](https://www.nuget.org/packages/HyperLiquid.Net)|
|Kraken|[JKorf/Kraken.Net](https://github.com/JKorf/Kraken.Net)|[![Nuget version](https://img.shields.io/nuget/v/KrakenExchange.net.svg?style=flat-square)](https://www.nuget.org/packages/KrakenExchange.Net)|
|Kucoin|[JKorf/Kucoin.Net](https://github.com/JKorf/Kucoin.Net)|[![Nuget version](https://img.shields.io/nuget/v/Kucoin.net.svg?style=flat-square)](https://www.nuget.org/packages/Kucoin.Net)|
|LBank|[JKorf/LBank.Net](https://github.com/JKorf/LBank.Net)|[![Nuget version](https://img.shields.io/nuget/v/LBank.net.svg?style=flat-square)](https://www.nuget.org/packages/LBank.Net)|
|Mexc|[JKorf/Mexc.Net](https://github.com/JKorf/Mexc.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.Mexc.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.Mexc.Net)|
|OKX|[JKorf/OKX.Net](https://github.com/JKorf/OKX.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.OKX.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.OKX.Net)|
|Pionex|[JKorf/Pionex.Net](https://github.com/JKorf/Pionex.Net)|[![Nuget version](https://img.shields.io/nuget/v/Pionex.net.svg?style=flat-square)](https://www.nuget.org/packages/Pionex.Net)|
|Polymarket|[JKorf/Polymarket.Net](https://github.com/JKorf/Polymarket.Net)|[![Nuget version](https://img.shields.io/nuget/v/Polymarket.net.svg?style=flat-square)](https://www.nuget.org/packages/Polymarket.Net)|
|Tapbit|[JKorf/Tapbit.Net](https://github.com/JKorf/Tapbit.Net)|[![Nuget version](https://img.shields.io/nuget/v/Tapbit.net.svg?style=flat-square)](https://www.nuget.org/packages/Tapbit.Net)|
|Toobit|[JKorf/Toobit.Net](https://github.com/JKorf/Toobit.Net)|[![Nuget version](https://img.shields.io/nuget/v/Toobit.net.svg?style=flat-square)](https://www.nuget.org/packages/Toobit.Net)|
|Upbit|[JKorf/Upbit.Net](https://github.com/JKorf/Upbit.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Upbit.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Upbit.Net)|
|Weex|[JKorf/Weex.Net](https://github.com/JKorf/Weex.Net)|[![Nuget version](https://img.shields.io/nuget/v/Weex.net.svg?style=flat-square)](https://www.nuget.org/packages/Weex.Net)|
|WhiteBit|[JKorf/WhiteBit.Net](https://github.com/JKorf/WhiteBit.Net)|[![Nuget version](https://img.shields.io/nuget/v/WhiteBit.net.svg?style=flat-square)](https://www.nuget.org/packages/WhiteBit.Net)|
|XT|[JKorf/XT.Net](https://github.com/JKorf/XT.Net)|[![Nuget version](https://img.shields.io/nuget/v/XT.net.svg?style=flat-square)](https://www.nuget.org/packages/XT.Net)|

When using multiple of these API's the [CryptoClients.Net](https://github.com/JKorf/CryptoClients.Net) package can be used which combines this and the other packages and allows easy access to all exchange API's.

## Discord
[![Nuget version](https://img.shields.io/discord/847020490588422145?style=for-the-badge)](https://discord.gg/MSpeEtSY8t)  
A Discord server is available [here](https://discord.gg/MSpeEtSY8t). For discussion and/or questions around the CryptoExchange.Net and implementation libraries, feel free to join.

## Supported functionality

### REST
|API|Supported|Location|
|--|--:|--|
|Root|✓|`restClient.ExchangeApi.ExchangeData`|
|Account|✓|`restClient.ExchangeApi.Account`|
|Order|✓|`restClient.ExchangeApi.ExchangeData` / `restClient.ExchangeApi.Trading`|
|Transaction|✓|`restClient.ExchangeApi.Account` (sendTx handled internally)|
|Announcement|✓|`restClient.ExchangeApi.ExchangeData`|
|Apikeys|Partial|`restClient.ExchangeApi.Account`|
|Candlestick|✓|`restClient.ExchangeApi.ExchangeData`|
|Bridge|X||
|Funding|✓|`restClient.ExchangeApi.ExchangeData`|
|Notification|X||
|Info|X||
|Referral|X||
|Fee Credits|X||
|RFQ|X||
|API Explorer|X||

### WebSocket
|API|Supported|Location|
|--|--:|--|
|Account subscriptions|✓|`socketClient.FuturesApi.Account`|
|Account requests|✓|`socketClient.FuturesApi.Account`|
|Market data subscriptions|✓|`socketClient.FuturesApi.ExchangeData`|
|Trading subscriptions|✓|`socketClient.FuturesApi.Trading`|
|Order requests|✓|`socketClient.FuturesApi.Trading`|

## Support the project
Any support is greatly appreciated.

### Donate
Make a one time donation in a crypto currency of your choice. If you prefer to donate in a different currency or network send me a message.
   
**USDT (TRX)**  TKigKeJPXZYyMVDgMyXxMf17MWYia92Rjd 

### Sponsor
Alternatively, sponsor me on Github using [Github Sponsors](https://github.com/sponsors/JKorf). 

## Release notes
* Version 1.13.0 - 17 Dec 2026
    * Updated CryptoExchange.Net to v13.9.0
    * Updated Shared API implementations to Lazy to reduce overhead when not used

* Version 1.12.0 - 08 Dec 2026
    * Updated CryptoExchange.Net to v13.6.0
    * Added LighterClientOrderBookFactory and IClientOrderBookFactory DI service
    * Added Shared API SubscribeIncrementalOrderBookOptions implementations
    * Updated default Shared API order book limits to the max available limit
    * Fixed Test environment websocket connection

* Version 1.11.0 - 01 Dec 2026
    * Added Test environment support
    * Added Trading.PlaceGroupdOrdersAsync endpoint
    * Added MarketType deserialization values
    * Added OpenInterestUsd, OpenInterestLimit, MarketDeployer to LighterSymbolPerpDetails model
    * Added OpenInterestUsd, OpenInterestLimit, MarketDeployer to LighterSymbol model
    * Added MarketSymbol, MakerAllocatedUsdcBefore, MakerAllocatedUsdcAfter to LighterTrade model
    * Added MarketDeployer to LighterSymbolSpotDetails model
    * Fixed order placement for certain order types
    * Updated XML docs references
    * Fixed Shared API GetFuturesSymbolsAsync throwing error because of duplicate symbols

* Version 1.10.0 - 27 Nov 2026
    * Updated CryptoExchange.Net to v13.4.0
    * Fixed Shared API GetFuturesSymbolsAsync calling GetSpotSymbolsOptions validation

* Version 1.9.0 - 17 Nov 2026
    * Updated CryptoExchange.Net to v13.3.0
    * Updated signing binaries from v1.0.6 to v1.0.12
    * Added support for OSX-x64
    * Added stpMode and stpEquality parameters to order endpoints
    * Added orderVersion parameter to EditOrderAsync
    * Added optional symbol parameter to CancelAllOrdersAsync
    * Improved nonce tracking
    * Updated integrator logic to check account tier
    * Updated SymbolId type from int to long
    * Fixed swapped output GenerateApiKey

* Version 1.8.0 - 04 Nov 2026
    * Updated CryptoExchange.Net to 13.2.3
    * Added CryptoExchange.Net.Web3 13.0.0 reference
    * Updated LighterCredentials to use CryptoExchange.Net.Web3 EthKey
    * Updated private key signing

* Version 1.7.1 - 27 Oct 2026
    * Updated CryptoExchange.Net to v13.2.2
    * Updated Shared API fee calculation

* Version 1.7.0 - 30 Sep 2026
    * Updated CryptoExchange.Net to V13.1.0
    * Added OpenInterest, SettlementCap, SettlementPrice and IsFrozen to symbol models

* Version 1.6.0 - 24 Sep 2026
    * Updated CryptoExchange.Net to v13.0.0
    * Shared APIs
      * Added SharedApi V2 support
      * Added `.SharedApi` property to clients
      * Added `(I)LighterSharedApiClient` containing all V2 SharedApi references
      * Added `SharedApi` to `LighterOptions` to provide SharedApi related options
      * See https://cryptoexchange.jkorf.dev/docs/shared-api?sharedApiVersion=v2 for more info about the V2 update and https://github.com/JKorf/CryptoExchange.Net/blob/master/docs/SHARED_API_V2_MIGRATION.md for migrating from V1
      * SharedApi V1 will still be supported 
    * Rate limiting
      * Added rate limit admission callback to client options to allow rate limit admission ruling on request definition
      * Added `WithRateLimitAdmissionAsync` to client to allow rate limit admission ruling on a specific request
      * Update rate limit safety margin logic
      * Fixed some rate limit calculation issues
    * Request coalescing
      * Sending identical public GET requests on the same client at the same time will only send a single request to the server and use the same response
      * Coalescing is enabled by default and can be disabled with the `RequestCoalescingEnabled` client option

* Version 1.5.1 - 01 Sep 2026
    * Updated CryptoExchange.Net to v12.5.1
    * Fixed exception in Shared GetFuturesSymbolsAsync endpoint response parsing

* Version 1.5.0 - 21 Aug 2026
    * Updated to CryptoExchange.Net v12.5.0
    * Added Shared ISpotOrderManagementSocketClient, IFuturesOrderManagementSocketClient implementations
    * Added MakerFeePercentage, TakerFeePercentage to SharedSpotSymbol mapping
    * Added MakerFeePercentage, TakerFeePercentage to SharedFuturesSymbol mapping
    * Added PricedOnly value to EnabledStatus Enum
    * Updated Shared PlaceSpotOrderAsync, PlaceFuturesOrderAsync and ClosePositionAsync to return null value for SharedId instead of the client order id

* Version 1.4.0 - 29 Jul 2026
    * Updated CryptoExchange.Net to version 12.4.0
    * Added calculation of AveragePrice on Shared order models if data is available and AveragePrice is not set
    * Added DebuggerDisplay attributes to Result models
    * Added AveragePrice property to SharedQuantity model
    * Added Multiplier to LighterAsset model
    * Updated LighterSymbol and LighterSymbolDetails with missing properties
    * Updated Shared GetFuturesSymbolsAsync implementation with new data
    * Updated SharedFuturesTicker, SharedSpotTicker, SharedTrade and SharedKline to use SharedOrderQuantity for volumes/quantities

* Version 1.3.0 - 21 Jul 2026
    * Updated CryptoExchange.Net to v12.2.0 
    * Added SpotSymbolCatalog to Shared ISpotSymbolRestClient interface
    * Added FuturesSymbolCatalog to Shared IFuturesSymbolRestClient interface
    * Added BaseAssetType, BaseAssetSubType, QuoteAssetType and QuoteAssetSubType to GetSymbolsRequest model
    * Added DisplayName to SharedSpotSymbol and SharedFuturesSymbol models
    * Added BaseAssetType, BaseAssetSubType, QuoteAssetType and QuoteAssetSubType to SharedSpotSymbol and SharedFuturesSymbol models
    * Added DebuggerDisplay attributes to Shared models
    * Added restClient.ExchangeApi.ExchangeData.GetTokensAsync endpoint

* Version 1.2.2 - 14 Jul 2026
    * Fixed Shared API UserTrades incorrect order side parsing

* Version 1.2.1 - 13 Jul 2026
    * Updated LighterAccountUpdate model fixing deserialization issue when FundingHistories is set
    * Fixed exception during authentication when retrying requests

* Version 1.2.0 - 09 Jul 2026
    * Updated CryptoExchange.Net to v12.1.0

* Version 1.1.6 - 08 Jul 2026
    * Fixed missing parameters in SignModifyOrderDelegate causing EditOrderAsync to fail

* Version 1.1.5 - 07 Jul 2026
    * Fixed hardcoded price scaling logic

* Version 1.1.4 - 06 Jul 2026
    * Fixed hardcoded price scaling logic

* Version 1.1.3 - 04 Jul 2026
    * Fixed automatic refresh of auth tokens after expiry

* Version 1.1.2 - 04 Jul 2026
    * Fixed signer libs not getting included in output

* Version 1.1.1 - 03 Jul 2026
    * Fixed native library finding when using NuGet package

* Version 1.1.0 - 03 Jul 2026
    * Added IFundingRateRestClient Shared API implementation
    * Updated authentication, added L1 signing support
    * Fixed missing namespaces for some enums
    * Fixed libraries not getting included in Nuget/publish

    * Notes for updating:
        * API credentials providing has been updated to now take a EthKey object, for example `new LighterCredentials(EthKey.FromPublicKey(..), ..)`

* Version 1.0.1 - 30 Jun 2026
    * Fixed WebSocket unsubscribe not working correctly

* Version 1.0.0 - 29 Jun 2026
    * Initial release
