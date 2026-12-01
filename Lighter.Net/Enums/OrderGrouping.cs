using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Lighter.Net.Enums
{
    /// <summary>
    /// Order grouping
    /// </summary>
    [JsonConverter(typeof(EnumConverter<OrderGrouping>))]
    public enum OrderGrouping
    {
        /// <summary>
        /// ["<c>1</c>"] One triggers other
        /// </summary>
        [Map("1")]
        Oto = 1,
        /// <summary>
        /// ["<c>2</c>"] One cancels other
        /// </summary>
        [Map("2")]
        Oco = 2,
        /// <summary>
        /// ["<c>3</c>"] One triggers other, cancels other
        /// </summary>
        [Map("3")]
        Otoco = 3,
    }
}
