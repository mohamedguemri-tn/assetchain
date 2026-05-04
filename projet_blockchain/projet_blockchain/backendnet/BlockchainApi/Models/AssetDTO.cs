using System.Numerics;
using Nethereum.ABI.FunctionEncoding.Attributes;

namespace BlockchainApi.Models
{
    [FunctionOutput]
    public class AssetDTO : IFunctionOutputDTO
    {
        [Parameter("uint256", "id", 1)]
        public BigInteger Id { get; set; }

        [Parameter("uint256", "value", 2)]
        public BigInteger Value { get; set; }

        [Parameter("address", "owner", 3)]
        public string Owner { get; set; }

        [Parameter("bool", "isTokenized", 4)]
        public bool IsTokenized { get; set; }

        [Parameter("uint256", "tokenAmount", 5)]
        public BigInteger TokenAmount { get; set; }
    }
}
