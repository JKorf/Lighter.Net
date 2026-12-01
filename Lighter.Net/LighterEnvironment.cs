using CryptoExchange.Net.Objects;
using Lighter.Net.Objects;

namespace Lighter.Net
{
    /// <summary>
    /// Lighter environments
    /// </summary>
    public class LighterEnvironment : TradeEnvironment
    {
        /// <summary>
        /// Rest API address
        /// </summary>
        public string RestClientAddress { get; }

        /// <summary>
        /// Socket API address
        /// </summary>
        public string SocketClientAddress { get; }

        /// <summary>
        /// Layer 2 (signing) chain id
        /// </summary>
        public int L2ChainId { get; set; }

        internal LighterEnvironment(
            string name,
            string restAddress,
            string streamAddress,
            int l2ChainId) :
            base(name)
        {
            RestClientAddress = restAddress;
            SocketClientAddress = streamAddress;
            L2ChainId = l2ChainId;
        }

        /// <summary>
        /// ctor for DI, use <see cref="CreateCustom"/> for creating a custom environment
        /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public LighterEnvironment() : base(TradeEnvironmentNames.Live)
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        { }

        /// <summary>
        /// Get the Lighter environment by name
        /// </summary>
        public static LighterEnvironment? GetEnvironmentByName(string? name)
         => name switch
         {
             TradeEnvironmentNames.Live => Live,
             TradeEnvironmentNames.Testnet => Test,
             "" => Live,
             null => Live,
             _ => default
         };

        /// <summary>
        /// Available environment names
        /// </summary>
        /// <returns></returns>
        public static string[] All => [Live.Name, Test.Name];

        /// <summary>
        /// Live environment
        /// </summary>
        public static LighterEnvironment Live { get; }
            = new LighterEnvironment(TradeEnvironmentNames.Live,
                                     LighterApiAddresses.Default.RestClientAddress,
                                     LighterApiAddresses.Default.SocketClientAddress,
                                     304);

        /// <summary>
        /// Live environment
        /// </summary>
        public static LighterEnvironment Test { get; }
            = new LighterEnvironment(TradeEnvironmentNames.Testnet,
                                     LighterApiAddresses.Test.RestClientAddress,
                                     LighterApiAddresses.Test.SocketClientAddress,
                                     300);

        /// <summary>
        /// Create a custom environment
        /// </summary>
        public static LighterEnvironment CreateCustom(
                        string name,
                        string spotRestAddress,
                        string spotSocketStreamsAddress,
                        int l2ChainId)
            => new LighterEnvironment(name, spotRestAddress, spotSocketStreamsAddress, l2ChainId);
    }
}
