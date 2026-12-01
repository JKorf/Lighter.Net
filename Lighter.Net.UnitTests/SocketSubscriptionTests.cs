using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Testing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using System.Threading.Tasks;
using Lighter.Net.Clients;
using Lighter.Net.Objects.Models;
using Lighter.Net.Objects.Options;
using Lighter.Net.Objects;
using CryptoExchange.Net.Web3;

namespace Lighter.Net.UnitTests
{
    [TestFixture]
    public class SocketSubscriptionTests
    {
        [Test]
        public async Task ValidateSubscriptions()
        {
            var logger = new LoggerFactory();
            logger.AddProvider(new TraceLoggerProvider());

            var client = new LighterSocketClient(Options.Create(new LighterSocketOptions
            {
                ApiCredentials = new LighterCredentials(EthKey.FromPublicAddress("0x0000000000000000000000000000000000000000"), 1, 1, "1"),
                Environment = LighterEnvironment.CreateCustom("UnitTest", LighterApiAddresses.Default.RestClientAddress, LighterApiAddresses.Default.SocketClientAddress, 300)
            }), logger);
            var tester = new SocketSubscriptionValidator<LighterSocketClient>(client, "Subscriptions/Exchange", "wss://mainnet.zklighter.elliot.ai/stream");
            await tester.ValidateAsync<LighterSpotTickerUpdate>((client, handler) => client.ExchangeApi.ExchangeData.SubscribeToSpotTickerUpdatesAsync("ETH/USDC", handler), "SpotTicker");
            await tester.ValidateAsync<LighterKlineUpdate>((client, handler) => client.ExchangeApi.ExchangeData.SubscribeToKlineUpdatesAsync("ETH/USDC", Enums.KlineInterval.OneHour, handler), "Kline");

            await tester.ValidateAsync<LighterAccountUpdate>((client, handler) => client.ExchangeApi.Account.SubscribeToAccountUpdatesAsync(null, handler), "Accounts", ignoreProperties: ["shares"]);
            await tester.ValidateAsync<LighterAccountUpdate>((client, handler) => client.ExchangeApi.Account.SubscribeToAccountUpdatesAsync(null, handler), "Accounts2", ignoreProperties: ["shares"]);
        }

        [TestCase]
        public async Task ValidateConcurrentSpotSubscriptions()
        {
            var logger = new LoggerFactory();
            logger.AddProvider(new TraceLoggerProvider());

            var client = new LighterSocketClient(Options.Create(new LighterSocketOptions
            {
                Environment = LighterEnvironment.CreateCustom("UnitTest", LighterApiAddresses.Default.RestClientAddress, LighterApiAddresses.Default.SocketClientAddress, 300),
                OutputOriginalData = true
            }), logger);

            var tester = new SocketSubscriptionValidator<LighterSocketClient>(client, "Subscriptions/Exchange", "wss://mainnet.zklighter.elliot.ai/stream");
            await tester.ValidateConcurrentAsync<LighterKlineUpdate>(
                (client, handler) => client.ExchangeApi.ExchangeData.SubscribeToKlineUpdatesAsync("ETH/USDC", Enums.KlineInterval.OneDay, handler),
                (client, handler) => client.ExchangeApi.ExchangeData.SubscribeToKlineUpdatesAsync("ETH/USDC", Enums.KlineInterval.OneHour, handler),
                "Concurrent");
        }
    }
}
