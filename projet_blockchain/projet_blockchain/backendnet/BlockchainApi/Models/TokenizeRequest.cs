namespace BlockchainApi.Models
{
    public class TokenizeRequest
    {
        public int AssetId { get; set; }
        public string EthAmount { get; set; } // format wei (ex : "1000000000000000000" pour 1 ETH)
    }
}
